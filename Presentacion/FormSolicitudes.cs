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
    public partial class FormSolicitudes : Form
    {
        private SolicitudServicio servicio = new SolicitudServicio();
        public FormSolicitudes()
        {
            InitializeComponent();
            CargarClientes();
            CargarSolicitudes();
        }
        private void CargarClientes()
        {
            ClienteServicio servicioClientes = new ClienteServicio();
            cmbCliente.DataSource = servicioClientes.Listar();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = -1;
        }
        private void CargarSolicitudes()
        {
            dgvSolicitudes.DataSource = servicio.Listar();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCliente.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un cliente.");
                    return;
                }
                Solicitud solicitud = new Solicitud();
                solicitud.FechaSolicitud = dtpFechaSolicitud.Value;
                solicitud.EstadoSolicitud = "Pendiente";
                solicitud.Observaciones = txtObservaciones.Text;
                solicitud.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                servicio.Agregar(solicitud);
                CargarSolicitudes();
                MessageBox.Show("Solicitud registrada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la solicitud: " + ex.Message);
            }
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
            private void btnLimpiar_Click(object sender, EventArgs e){
            cmbCliente.SelectedIndex = -1;
            dtpFechaSolicitud.Value = DateTime.Today;
            txtObservaciones.Clear();
        }
    }
    }

