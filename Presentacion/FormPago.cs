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
    public partial class FormPago : Form{
        private PagoServicio servicioPago;
        private ContratacionServicio servicioContratacion;

        public FormPago(){
            InitializeComponent();
            servicioPago = new PagoServicio();
            servicioContratacion = new ContratacionServicio();
            CargarContrataciones();
            CargarPagos();
            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void CargarContrataciones(){
            cmbContratacion.DataSource = servicioContratacion.Listar();
            cmbContratacion.DisplayMember = "IdContratacion";
            cmbContratacion.ValueMember = "IdContratacion";
            cmbContratacion.SelectedIndex = -1;
        }

        private void CargarPagos(){
            dgvPagos.DataSource = null;
            dgvPagos.DataSource = servicioPago.Listar();
        }
        private void btnRegistrar_Click(object sender, EventArgs e){
            try{
                if (cmbContratacion.SelectedValue == null)throw new Exception("Debe seleccionar una contratación.");
                Pago pago = new Pago{
                    Importe = nudImporte.Value,
                    FechaPago = dtpFechaPago.Value.Date,
                    IdContratacion = Convert.ToInt32(cmbContratacion.SelectedValue)
                };
                servicioPago.Agregar(pago);
                MessageBox.Show("Pago registrado correctamente.");
                CargarPagos();
                LimpiarCampos();
            }
            catch (Exception ex){
                MessageBox.Show(ex.Message);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e){
            LimpiarCampos();
        }

        private void LimpiarCampos(){
            cmbContratacion.SelectedIndex = -1;
            nudImporte.Value = 0;
            dtpFechaPago.Value = DateTime.Today;
        }

        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}

