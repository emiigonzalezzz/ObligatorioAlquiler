using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Presentacion
{
    public partial class FormPreparacion : Form{
        public FormPreparacion(){
            InitializeComponent();
            CargarContrataciones();
            CargarPreparaciones();
            CargarEstados();
            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnVolver.Click += btnVolver_Click;
        }
        private PreparacionServicio servicio = new PreparacionServicio();
        private ContratacionServicio servicioContrataciones = new ContratacionServicio();
        private void CargarEstados(){
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En preparación");
            cmbEstado.Items.Add("Preparada");
            cmbEstado.SelectedIndex = 0;
        }
        private void CargarContrataciones(){
            List<Contratacion> contrataciones = servicioContrataciones.Listar();
            List<Contratacion> aceptadas = contrataciones
                .Where(c => c.EstadoContratacion == "Aceptada")
                .ToList();
            cmbContratacion.DataSource = aceptadas;
            cmbContratacion.DisplayMember = "IdContratacion";
            cmbContratacion.ValueMember = "IdContratacion";
            cmbContratacion.SelectedIndex = -1;
        }

        private void CargarPreparaciones(){
            dgvPreparaciones.DataSource = servicio.Listar();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbContratacion.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una contratación.");
                    return;
                }
                Preparacion preparacion = new Preparacion();
                preparacion.Fecha = dtpFecha.Value;
                preparacion.Estado = cmbEstado.SelectedItem.ToString();
                preparacion.Observaciones = txtObservaciones.Text.Trim();
                preparacion.IdContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
                servicio.Agregar(preparacion);
                CargarPreparaciones();
                MessageBox.Show("Preparación registrada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la preparación: " + ex.Message);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbContratacion.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            cmbEstado.SelectedIndex = 0;
            txtObservaciones.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
