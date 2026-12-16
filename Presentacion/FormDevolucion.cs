using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Entidades;
using System.Linq;

namespace Presentacion{
    public partial class FormDevolucion : Form{
        private DevolucionServicio servicio = new DevolucionServicio();
        private DetalleDevolucionServicio servicioDetalles = new DetalleDevolucionServicio();
        private ContratacionServicio servicioContrataciones = new ContratacionServicio();
        private DetalleContratacionServicio servicioDetallesContratacion = new DetalleContratacionServicio();
        private EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
        private ReservaEquipoServicio servicioReservas = new ReservaEquipoServicio();
        private List<DetalleDevolucion> detallesDevolucion = new List<DetalleDevolucion>();
        private List<CargoAdicional> cargosAdicionales = new List<CargoAdicional>();
        public FormDevolucion(){
            InitializeComponent();
            CargarContrataciones();
            CargarEstadosGeneral();
            CargarEstadosRecibidos();
            cmbContratacion.SelectedIndexChanged += cmbContratacion_SelectedIndexChanged;
        }

        private void CargarContrataciones(){
            cmbContratacion.DataSource = servicioContrataciones.Listar()
                .Where(c => c.EstadoContratacion == "Aceptada")
                .ToList();
            cmbContratacion.DisplayMember = "IdContratacion";
            cmbContratacion.ValueMember = "IdContratacion";
            cmbContratacion.SelectedIndex = -1;
        }
        private void CargarEstadosGeneral(){
            cmbEstadoGeneral.Items.Clear();
            cmbEstadoGeneral.Items.Add("En buen estado");
            cmbEstadoGeneral.Items.Add("Con daños");
            cmbEstadoGeneral.Items.Add("Fuera de servicio");
            cmbEstadoGeneral.SelectedIndex = -1;
        }
        private void CargarEstadosRecibidos(){
            cmbEstadoRecibido.Items.Clear();
            cmbEstadoRecibido.Items.Add("En buen estado");
            cmbEstadoRecibido.Items.Add("Con daños");
            cmbEstadoRecibido.Items.Add("Fuera de servicio");
            cmbEstadoRecibido.SelectedIndex = -1;
        }
        private void CargarEquipamientos(){
            if (cmbContratacion.SelectedIndex == -1)
                return;
            int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
            List<DetalleContratacion> detalles = servicioDetallesContratacion.ListarPorContratacion(idContratacion);
            List<ReservaEquipo> reservas = servicioReservas.ListarPorContratacion(idContratacion);
            List<Equipamiento> equipamientos = servicioEquipamiento.Listar();
            List<int> idsEquipamientos = new List<int>();
            foreach (DetalleContratacion detalle in detalles){
                Equipamiento equipo = equipamientos.FirstOrDefault(e => e.IdEquipamiento == detalle.IdEquipamiento);
                if (equipo != null && (equipo.PorCantidad != null || (equipo.Individualizable != null && !reservas.Any(r => r.IdEquipamiento == equipo.IdEquipamiento)))){
                    idsEquipamientos.Add(equipo.IdEquipamiento);
                }
            }
            foreach (ReservaEquipo reserva in reservas){
                if (reserva.EstadoReserva == "Activa"){
                    idsEquipamientos.Add(reserva.IdEquipamiento);
                }
            }
            cmbEquipamiento.DataSource = equipamientos
                .Where(e => idsEquipamientos.Contains(e.IdEquipamiento))
                .Distinct()
                .ToList();
            cmbEquipamiento.DisplayMember = "Nombre";
            cmbEquipamiento.ValueMember = "IdEquipamiento";
            cmbEquipamiento.SelectedIndex = -1;
        }
        private void cmbContratacion_SelectedIndexChanged(object sender, EventArgs e){
            CargarEquipamientos();
        }
        private void CargarDetallesEnGrilla(){
            dgvDetallesDevolucion.DataSource = null;
            dgvDetallesDevolucion.DataSource = detallesDevolucion.ToList();
            dgvDetallesDevolucion.Columns["IdDetalleDevolucion"].Visible = false;
            dgvDetallesDevolucion.Columns["IdDevolucion"].Visible = false;
            dgvDetallesDevolucion.Columns["IdEquipamiento"].HeaderText = "ID Equipamiento";
            dgvDetallesDevolucion.Columns["EstadoRecibido"].HeaderText = "Estado recibido";
            dgvDetallesDevolucion.Columns["DañoDetectado"].HeaderText = "Daño detectado";
            dgvDetallesDevolucion.Columns["Faltante"].HeaderText = "Cantidad faltante";
            dgvDetallesDevolucion.Columns["CantidadRecibida"].HeaderText = "Cantidad recibida";
            dgvDetallesDevolucion.Columns["Observaciones"].HeaderText = "Observaciones";
        }
        private void dtpFechaHora_ValueChanged(object sender, EventArgs e)
        {

        }

        private void FormDevolucion_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e){
            if (cmbContratacion.SelectedIndex == -1){
                MessageBox.Show("Debe seleccionar una contratación.");
                return;
            }
            if (cmbEstadoGeneral.SelectedIndex == -1){
                MessageBox.Show("Debe indicar el estado general.");
                return;
            }
            if (detallesDevolucion.Count == 0){
                MessageBox.Show("Debe agregar al menos un detalle de devolución.");
                return;
            }
            int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
            List<DetalleContratacion> detallesContratados = servicioDetallesContratacion.ListarPorContratacion(idContratacion);
            List<ReservaEquipo> reservasContratacion = servicioReservas.ListarPorContratacion(idContratacion);
            List<Devolucion> devolucionesAnteriores = servicio.Listar().Where(d => d.IdContratacion == idContratacion).ToList();
            List<DetalleDevolucion> detallesAnteriores = servicioDetalles.Listar().Where(d => devolucionesAnteriores.Any(v => v.IdDevolucion == d.IdDevolucion)).ToList();
            Dictionary<int, int> cantidadesContabilizadas = new Dictionary<int, int>();
            foreach (DetalleDevolucion detalle in detallesAnteriores.Concat(detallesDevolucion)){
                int idOriginal = detalle.IdEquipamiento;
                ReservaEquipo reserva = reservasContratacion.Where(r => r.IdEquipamiento == detalle.IdEquipamiento).OrderByDescending(r => r.EstadoReserva == "Activa").FirstOrDefault();
                if (reserva != null)idOriginal = reserva.IdEquipamientoContratado;
                if (!cantidadesContabilizadas.ContainsKey(idOriginal))cantidadesContabilizadas[idOriginal] = 0;
                cantidadesContabilizadas[idOriginal] += detalle.CantidadRecibida + detalle.Faltante;
            }
            foreach (var cantidad in cantidadesContabilizadas){
                bool equipamientoContratado = detallesContratados.Any(d => d.IdEquipamiento == cantidad.Key);
                if (!equipamientoContratado && cantidad.Value > 0){
                    MessageBox.Show("Hay unidades contabilizadas que no pertenecen a esta contratación.");
                    return;
                }
            }
            foreach (var grupo in detallesContratados.GroupBy(d => d.IdEquipamiento)){
                int cantidadContratada = grupo.Sum(d => d.CantidadContratada);
                int cantidadContabilizada = cantidadesContabilizadas.ContainsKey(grupo.Key) ? cantidadesContabilizadas[grupo.Key] : 0;
                if (cantidadContabilizada != cantidadContratada){
                    MessageBox.Show("La cantidad recibida más la cantidad faltante debe coincidir con el total contratado para cada equipamiento.");
                    return;
                }
            }
            try{
                Devolucion devolucion = new Devolucion();
                devolucion.FechaHora = dtpFechaHora.Value;
                devolucion.EstadoGeneral = cmbEstadoGeneral.SelectedItem.ToString();
                devolucion.Observaciones = txtObservaciones.Text.Trim();
                devolucion.IdContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
                servicio.AgregarCompleta(devolucion, detallesDevolucion, cargosAdicionales);
                dgvDevoluciones.DataSource = null;
                dgvDevoluciones.DataSource = servicio.Listar();
                MessageBox.Show("Devolución registrada correctamente.");
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex){
                MessageBox.Show(ex.Message, "Error al registrar devolución", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e){
            cmbContratacion.SelectedIndex = -1;
            dtpFechaHora.Value = DateTime.Now;
            cmbEstadoGeneral.SelectedIndex = -1;
            txtObservaciones.Clear();
            cmbEquipamiento.DataSource = null;
            cmbEstadoRecibido.SelectedIndex = -1;
            txtDañoDetectado.Clear();
            nudFaltante.Value = 0;
            nudCantidadRecibida.Value = 0;
            txtObservacionesDetalle.Clear();
            detallesDevolucion.Clear();
            dgvDetallesDevolucion.DataSource = null;
            cargosAdicionales.Clear();
            btnAgregarCargo.Text = "Agregar cargo adicional";
        }

        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e){
            if (cmbEquipamiento.SelectedIndex == -1){
                MessageBox.Show("Debe seleccionar un equipamiento.");
                return;
            }
            if (cmbEstadoRecibido.SelectedIndex == -1){
                MessageBox.Show("Debe seleccionar el estado recibido.");
                return;
            }
            Equipamiento equipo = (Equipamiento)cmbEquipamiento.SelectedItem;
            int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
            List<DetalleContratacion> detallesContratados = servicioDetallesContratacion.ListarPorContratacion(idContratacion);
            int cantidadContratada = 0;
            if (equipo.Individualizable != null){
                ReservaEquipo reservaActiva = servicioReservas.ListarPorContratacion(idContratacion).FirstOrDefault(r => r.IdEquipamiento == equipo.IdEquipamiento && r.EstadoReserva == "Activa");
                if (reservaActiva != null){
                    List<ReservaEquipo> reservas = servicioReservas.ListarPorContratacion(idContratacion);
                    cantidadContratada = reservas.Count(r => r.EstadoReserva == "Activa" && r.IdEquipamiento == equipo.IdEquipamiento);
                }
                else{
                    cantidadContratada = detallesContratados.Where(d => d.IdEquipamiento == equipo.IdEquipamiento).Sum(d => d.CantidadContratada);
                }
            }
            else{
                cantidadContratada = detallesContratados.Where(d => d.IdEquipamiento == equipo.IdEquipamiento).Sum(d => d.CantidadContratada);
            }
            int cantidadYaIngresada = detallesDevolucion.Where(d => d.IdEquipamiento == equipo.IdEquipamiento).Sum(d => d.CantidadRecibida + d.Faltante);
            int cantidadAIngresar = Convert.ToInt32(nudCantidadRecibida.Value) + Convert.ToInt32(nudFaltante.Value);
            if (cantidadYaIngresada + cantidadAIngresar > cantidadContratada){
                MessageBox.Show("La cantidad recibida y faltante supera la cantidad contratada.");
                return;
            }
            DetalleDevolucion detalle = new DetalleDevolucion();
            detalle.IdEquipamiento = equipo.IdEquipamiento;
            detalle.EstadoRecibido = cmbEstadoRecibido.SelectedItem.ToString();
            detalle.DañoDetectado = txtDañoDetectado.Text.Trim();
            detalle.Faltante = Convert.ToInt32(nudFaltante.Value);
            detalle.CantidadRecibida = Convert.ToInt32(nudCantidadRecibida.Value);
            detalle.Observaciones = txtObservacionesDetalle.Text.Trim();
            detallesDevolucion.Add(detalle);
            CargarDetallesEnGrilla();
            cmbEquipamiento.SelectedIndex = -1;
            cmbEstadoRecibido.SelectedIndex = -1;
            txtDañoDetectado.Clear();
            nudFaltante.Value = 0;
            nudCantidadRecibida.Value = 0;
            txtObservacionesDetalle.Clear();
        }
        private void btnQuitarDetalle_Click(object sender, EventArgs e){
            if (dgvDetallesDevolucion.SelectedRows.Count == 0){
                MessageBox.Show("Debe seleccionar un equipo de la grilla.");
                return;
            }
            int indice = dgvDetallesDevolucion.SelectedRows[0].Index;
            if (indice >= 0 && indice < detallesDevolucion.Count){
                detallesDevolucion.RemoveAt(indice);
                CargarDetallesEnGrilla();
            }
        }

        private void btnAgregarCargo_Click(object sender, EventArgs e){
            if (cmbContratacion.SelectedIndex == -1){
                MessageBox.Show("Seleccioná una contratación primero.");
                return;
            }
            using (FormCargoAdicional formulario = new FormCargoAdicional()){
                if (formulario.ShowDialog() == DialogResult.OK){
                    CargoAdicional cargo = formulario.Cargo;
                    cargo.IdContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
                    cargosAdicionales.Add(cargo);
                    btnAgregarCargo.Text = "Cargos agregados: " + cargosAdicionales.Count;
                    MessageBox.Show("Cargo adicional agregado correctamente.");
                }
            }
        }
    }
}
