using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormContrataciones : Form{
        private ContratacionServicio servicio = new ContratacionServicio();
        private DetalleContratacionServicio servicioDetalles = new DetalleContratacionServicio();
        private ReservaEquipoServicio servicioReservas = new ReservaEquipoServicio();
        private TarifaServicio servicioTarifas = new TarifaServicio();
        private DetalleSolicitudServicio servicioDetalleSolicitud = new DetalleSolicitudServicio();
        private DataTable tablaDetalles;
        public FormContrataciones(){
            InitializeComponent();
            btnSustituirEquipo.Click += btnSustituirEquipo_Click;
            CargarSolicitudes();
            CargarEstados();
            CargarContrataciones();
            CargarEquipamientos();
            CargarTarifas();
            InicializarDetalles();
            cmbEquipamiento.SelectedIndexChanged += cmbEquipamiento_SelectedIndexChanged;
            cmbSolicitud.SelectedIndexChanged += cmbSolicitud_SelectedIndexChanged;

        }
        private void InicializarDetalles(){
            tablaDetalles = new DataTable();
            tablaDetalles.Columns.Add("IdEquipamiento", typeof(int));
            tablaDetalles.Columns.Add("IdTarifa", typeof(int));
            tablaDetalles.Columns.Add("Equipamiento", typeof(string));
            tablaDetalles.Columns.Add("Cantidad", typeof(int));
            tablaDetalles.Columns.Add("Precio unitario", typeof(decimal));
            dgvDetallesContratacion.DataSource = tablaDetalles;
            dgvDetallesContratacion.Columns["IdEquipamiento"].Visible = false;
            dgvDetallesContratacion.Columns["IdTarifa"].Visible = false;
        }
        private void CargarSolicitudes(){
            SolicitudServicio servicioSolicitudes = new SolicitudServicio();
            cmbSolicitud.DataSource = servicioSolicitudes.Listar();
            cmbSolicitud.DisplayMember = "IdSolicitud";
            cmbSolicitud.ValueMember = "IdSolicitud";
            cmbSolicitud.SelectedIndex = -1;}
        private void CargarContrataciones(){
            dgvContrataciones.DataSource = servicio.Listar();
        }
        private void CargarEstados(){
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Aceptada");
            cmbEstado.SelectedIndex = 0;
        }
        private void CargarTarifas(){
            cmbTarifa.DataSource = servicioTarifas.Listar();
            cmbTarifa.DisplayMember = "Precio";
            cmbTarifa.ValueMember = "IdTarifa";
            cmbTarifa.SelectedIndex = -1;
        }
        private void cmbEquipamiento_SelectedIndexChanged(object sender, EventArgs e){
            if (cmbEquipamiento.SelectedIndex == -1)
                return;
            Equipamiento equipo = (Equipamiento)cmbEquipamiento.SelectedItem;
            List<Tarifa> tarifas = servicioTarifas.Listar();
            List<Tarifa> tarifasFiltradas = new List<Tarifa>();
            foreach (Tarifa tarifa in tarifas){
                if (tarifa.IdTipoEquipamiento == equipo.IdTipoEquipamiento){
                    tarifasFiltradas.Add(tarifa);
                }
            }
            cmbTarifa.DataSource = null;
            cmbTarifa.DataSource = tarifasFiltradas;
            cmbTarifa.DisplayMember = "Precio";
            cmbTarifa.ValueMember = "IdTarifa";
            cmbTarifa.SelectedIndex = -1;
        }
        private void CargarEquipamientos(){
            EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
            cmbEquipamiento.DataSource = servicioEquipamiento.Listar();
            cmbEquipamiento.DisplayMember = "Nombre";
            cmbEquipamiento.ValueMember = "IdEquipamiento";
            cmbEquipamiento.SelectedIndex = -1;
        }
        private List<DetalleSolicitud> ObtenerDetallesSolicitud(){
            if (cmbSolicitud.SelectedIndex == -1)
                return new List<DetalleSolicitud>();
            int idSolicitud = Convert.ToInt32(cmbSolicitud.SelectedValue);
            return servicioDetalleSolicitud.ListarPorSolicitud(idSolicitud);
        }
        private void CargarEquipamientosSolicitados(){
            List<DetalleSolicitud> detalles = ObtenerDetallesSolicitud();
            List<Equipamiento> equipamientos = new List<Equipamiento>();
            EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
            List<Equipamiento> todos = servicioEquipamiento.Listar();
            foreach (Equipamiento equipo in todos){
                foreach (DetalleSolicitud detalle in detalles){
                    if (equipo.IdTipoEquipamiento == detalle.IdTipoEquipamiento){
                        equipamientos.Add(equipo);
                        break;
                    }
                }
            }
            cmbEquipamiento.DataSource = null;
            cmbEquipamiento.DataSource = equipamientos;
            cmbEquipamiento.DisplayMember = "Nombre";
            cmbEquipamiento.ValueMember = "IdEquipamiento";
            cmbEquipamiento.SelectedIndex = -1;
        }
        private void cmbSolicitud_SelectedIndexChanged(object sender, EventArgs e){
            if (cmbSolicitud.SelectedIndex == -1)
                return;
            CargarEquipamientosSolicitados();
        }
        private void btnRegistrar_Click(object sender, EventArgs e){
            try{
                if (cmbSolicitud.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una solicitud.");
                    return;
                }
                if (tablaDetalles.Rows.Count == 0){
                    MessageBox.Show("Debe agregar al menos un equipamiento.");
                    return;
                }
                EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
                List<Equipamiento> todosLosEquipamientos = servicioEquipamiento.Listar();
                Contratacion contratacion = new Contratacion();
                contratacion.FechaContratacion = dtpFechaContratacion.Value;
                contratacion.EstadoContratacion = "Aceptada";
                contratacion.FechaInicioAlquiler = dtpFechaInicio.Value;
                contratacion.FechaFinAlquiler = dtpFechaFin.Value;
                contratacion.IdSolicitud = Convert.ToInt32(cmbSolicitud.SelectedValue);
                List<DetalleContratacion> detalles = new List<DetalleContratacion>();
                List<ReservaEquipo> reservas = new List<ReservaEquipo>();
                foreach (DataRow fila in tablaDetalles.Rows){
                    DetalleContratacion detalle = new DetalleContratacion();
                    detalle.CantidadContratada = Convert.ToInt32(fila["Cantidad"]);
                    detalle.PrecioUnitarioAcordado = Convert.ToDecimal(fila["Precio unitario"]);
                    detalle.IdEquipamiento = Convert.ToInt32(fila["IdEquipamiento"]);
                    detalle.IdTarifa = Convert.ToInt32(fila["IdTarifa"]);
                    detalles.Add(detalle);
                    foreach (Equipamiento equipo in todosLosEquipamientos){
                        if (equipo.IdEquipamiento == detalle.IdEquipamiento &&
                            equipo.Individualizable != null){
                            ReservaEquipo reserva = new ReservaEquipo();
                            reserva.FechaDesde = contratacion.FechaInicioAlquiler;
                            reserva.FechaHasta = contratacion.FechaFinAlquiler;
                            reserva.EstadoReserva = "Activa";
                            reserva.IdEquipamiento = detalle.IdEquipamiento;
                            reservas.Add(reserva);
                            break;
                        }
                    }
                }
                servicio.AceptarSolicitudCompleta(contratacion, detalles, reservas);
                tablaDetalles.Clear();
                CargarSolicitudes();
                CargarContrataciones();
                MessageBox.Show("Solicitud aceptada y contratación registrada correctamente.");
            }
            catch (Exception ex){
                MessageBox.Show("Error al aceptar la solicitud: " + ex.Message);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e){
            cmbSolicitud.SelectedIndex = -1;
            cmbEquipamiento.SelectedIndex = -1;
            cmbTarifa.DataSource = null;
            dtpFechaContratacion.Value = DateTime.Today;
            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today;
            nudCantidad.Value = 1;
            tablaDetalles.Clear();
        }
        private void btnCancelar_Click(object sender, EventArgs e){
            try{
                if (dgvContrataciones.CurrentRow == null){
                    MessageBox.Show("Debe seleccionar una contratación.");
                    return;
                }
                Contratacion contratacion = (Contratacion)dgvContrataciones.CurrentRow.DataBoundItem;
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de cancelar esta contratación?",
                    "Confirmar cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (resultado != DialogResult.Yes)
                    return;
                servicio.Cancelar(contratacion);
                CargarContrataciones();
                CargarSolicitudes();
                MessageBox.Show("Contratación cancelada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar la contratación: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e){
            try{
                if (cmbEquipamiento.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar un equipamiento.");
                    return;
                }
                if (cmbTarifa.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una tarifa.");
                    return;
                }
                if (nudCantidad.Value <= 0){
                    MessageBox.Show("La cantidad debe ser mayor a cero.");
                    return;
                }
                Equipamiento equipo = (Equipamiento)cmbEquipamiento.SelectedItem;
                if (equipo.Individualizable != null && nudCantidad.Value != 1){
                    MessageBox.Show("Para un equipo individualizado, la cantidad debe ser 1.");
                    return;
                }
                Tarifa tarifa = (Tarifa)cmbTarifa.SelectedItem;
                tablaDetalles.Rows.Add(equipo.IdEquipamiento, tarifa.IdTarifa, equipo.Nombre, Convert.ToInt32(nudCantidad.Value), tarifa.Precio);
                cmbEquipamiento.SelectedIndex = -1;
                cmbTarifa.DataSource = null;
                nudCantidad.Value = 1;
            }
            catch (Exception ex){
                MessageBox.Show("Error al agregar el detalle: " + ex.Message);
            }

        }
        private void btnQuitarDetalle_Click(object sender, EventArgs e){
            if (dgvDetallesContratacion.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un detalle para quitar.");
                return;
            }
            int indice = dgvDetallesContratacion.SelectedRows[0].Index;
            tablaDetalles.Rows.RemoveAt(indice);
        }
        private void btnSustituirEquipo_Click(object sender, EventArgs e){
            FormSustituirEquipo formulario = new FormSustituirEquipo();
            formulario.ShowDialog();
            CargarContrataciones();
        }
    }
}
