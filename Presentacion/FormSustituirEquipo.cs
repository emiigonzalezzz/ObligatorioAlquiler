using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormSustituirEquipo : Form
    {
        public FormSustituirEquipo()
        {
            InitializeComponent();
            CargarContrataciones();
            cmbContratacion.SelectedIndexChanged += cmbContratacion_SelectedIndexChanged;
            cmbReserva.SelectedIndexChanged += cmbReserva_SelectedIndexChanged;
            btnSustituir.Click += btnSustituir_Click;
            btnVolver.Click += btnVolver_Click;
        }
        private ContratacionServicio servicioContrataciones = new ContratacionServicio();
        private ReservaEquipoServicio servicioReservas = new ReservaEquipoServicio();
        private EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
        private void CargarContrataciones(){
            List<Contratacion> contrataciones = servicioContrataciones.Listar();
            List<Contratacion> aceptadas = new List<Contratacion>();
            foreach (Contratacion contratacion in contrataciones){
                if (contratacion.EstadoContratacion == "Aceptada")
                    aceptadas.Add(contratacion);
            }
            cmbContratacion.DataSource = aceptadas;
            cmbContratacion.DisplayMember = "IdContratacion";
            cmbContratacion.ValueMember = "IdContratacion";
            cmbContratacion.SelectedIndex = -1;
        }
        private void cmbContratacion_SelectedIndexChanged(object sender, EventArgs e){
            cmbReserva.DataSource = null;
            cmbUnidadSustituta.DataSource = null;
            if (cmbContratacion.SelectedIndex == -1)
                return;
            int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
            List<ReservaEquipo> reservas = servicioReservas.ListarPorContratacion(idContratacion);
            List<ReservaEquipo> reservasActivas = new List<ReservaEquipo>();
            foreach (ReservaEquipo reserva in reservas){
                if (reserva.EstadoReserva == "Activa")
                    reservasActivas.Add(reserva);
            }

            cmbReserva.DataSource = reservasActivas;
            cmbReserva.DisplayMember = "IdReserva";
            cmbReserva.ValueMember = "IdReserva";
            cmbReserva.SelectedIndex = -1;
        }
        private void CargarUnidadesSustitutas(){
            List<Equipamiento> equipos = servicioEquipamiento.Listar();
            List<Equipamiento> disponibles = new List<Equipamiento>();

            foreach (Equipamiento equipo in equipos){
                if (equipo.Estado == "Disponible" &&
                    equipo.Individualizable != null){
                    disponibles.Add(equipo);
                }
            }
            cmbUnidadSustituta.DataSource = disponibles;
            cmbUnidadSustituta.DisplayMember = "Nombre";
            cmbUnidadSustituta.ValueMember = "IdEquipamiento";
            cmbUnidadSustituta.SelectedIndex = -1;
        }
        private void cmbReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbUnidadSustituta.DataSource = null;
            if (cmbReserva.SelectedIndex == -1)
                return;
            CargarUnidadesSustitutas();
        }
        private void btnSustituir_Click(object sender, EventArgs e){
            try{
                if (cmbReserva.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una reserva.");
                    return;
                }
                if (cmbUnidadSustituta.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una unidad sustituta.");
                    return;
                }
                int idReserva = Convert.ToInt32(cmbReserva.SelectedValue);
                int idNuevoEquipamiento = Convert.ToInt32(cmbUnidadSustituta.SelectedValue);
                DialogResult resultado = MessageBox.Show(
                    "¿Confirma la sustitución de esta unidad?","Confirmar sustitución",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (resultado != DialogResult.Yes)
                    return;
                servicioReservas.Sustituir(idReserva, idNuevoEquipamiento);
                MessageBox.Show("Unidad sustituida correctamente.");
                cmbContratacion_SelectedIndexChanged(null, EventArgs.Empty);
            }
            catch (Exception ex){
                MessageBox.Show("Error al sustituir la unidad: " + ex.Message);
            }
        }
        private void FormSustituirEquipo_Load(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
