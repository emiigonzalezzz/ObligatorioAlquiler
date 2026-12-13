using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Entidades;
using Negocio;
using System.Linq;


namespace Presentacion
{
    public partial class FormEntrega : Form
    {
        public FormEntrega()
        {
            InitializeComponent();
            CargarContrataciones();
            CargarModalidades();
            CargarDepositos();
            CargarEntregas();
            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnVolver.Click += btnVolver_Click;
            cmbModalidad.SelectedIndexChanged += cmbModalidad_SelectedIndexChanged;
            cmbDeposito.Visible = false;
            lblDeposito.Visible = false;
            txtLugar.Visible = false;
            lblLugar.Visible = false;
        }
        private EntregaServicio servicio = new EntregaServicio();
        private ContratacionServicio servicioContrataciones = new ContratacionServicio();
        private DepositoServicio servicioDepositos = new DepositoServicio();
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
        private void CargarModalidades(){
            cmbModalidad.Items.Clear();
            cmbModalidad.Items.Add("Retiro en depósito");
            cmbModalidad.Items.Add("Envío a domicilio");
            cmbModalidad.SelectedIndex = -1;
        }
        private void CargarDepositos(){
            cmbDeposito.DataSource = servicioDepositos.Listar();
            cmbDeposito.DisplayMember = "Nombre";
            cmbDeposito.ValueMember = "IdDeposito";
            cmbDeposito.SelectedIndex = -1;
        }
        private void CargarEntregas()
        {
            dgvEntregas.DataSource = servicio.Listar();
        }
        private void cmbModalidad_SelectedIndexChanged(object sender, EventArgs e){
            if (cmbModalidad.SelectedIndex == -1)
                return;
            if (cmbModalidad.SelectedItem.ToString() == "Retiro en depósito"){
                cmbDeposito.Visible = true;
                lblDeposito.Visible = true;
                txtLugar.Visible = false;
                lblLugar.Visible = false;
            }
            else{
                cmbDeposito.Visible = false;
                lblDeposito.Visible = false;
                txtLugar.Visible = true;
                lblLugar.Visible = true;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e){
            try{
                if (cmbContratacion.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una contratación.");
                    return;
                }
                if (cmbModalidad.SelectedIndex == -1){
                    MessageBox.Show("Debe seleccionar una modalidad.");
                    return;
                }
                string lugar;

                if (cmbModalidad.SelectedItem.ToString() == "Retiro en depósito"){
                    if (cmbDeposito.SelectedIndex == -1){
                        MessageBox.Show("Debe seleccionar un depósito.");
                        return;
                    }
                    lugar = cmbDeposito.Text;
                }
                else{
                    if (string.IsNullOrWhiteSpace(txtLugar.Text)){
                        MessageBox.Show("Debe indicar la dirección de entrega.");
                        return;
                    }
                    lugar = txtLugar.Text.Trim();
                }
                Entrega entrega = new Entrega();
                entrega.FechaHora = dtpFechaHora.Value;
                entrega.Modalidad = cmbModalidad.SelectedItem.ToString();
                entrega.Lugar = lugar;
                entrega.IdContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);
                servicio.Agregar(entrega);
                CargarEntregas();
                MessageBox.Show("Entrega registrada correctamente.");
            }
            catch (Exception ex){
                MessageBox.Show("Error al registrar la entrega: " + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e){

        }
        private void btnLimpiar_Click(object sender, EventArgs e){
            cmbContratacion.SelectedIndex = -1;
            dtpFechaHora.Value = DateTime.Now;
            cmbModalidad.SelectedIndex = -1;
            cmbDeposito.SelectedIndex = -1;
            txtLugar.Clear();
            cmbDeposito.Visible = false;
            lblDeposito.Visible = false;
            txtLugar.Visible = false;
            lblLugar.Visible = false;
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}
