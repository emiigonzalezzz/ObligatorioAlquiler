using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Entidades;

namespace Presentacion{
    public partial class FormCargoAdicional : Form{
        public CargoAdicional Cargo { get; private set; }
        public FormCargoAdicional(){
            InitializeComponent();
        }
        private void btnAceptar_Click(object sender, EventArgs e){
            if (string.IsNullOrWhiteSpace(txtConcepto.Text))
            {
                MessageBox.Show("Ingresá el concepto del cargo.");
                return;
            }
            if (nudImporte.Value <= 0)
            {
                MessageBox.Show("El importe debe ser mayor que cero.");
                return;
            }
            Cargo = new CargoAdicional
            {
                Concepto = txtConcepto.Text.Trim(),
                Importe = nudImporte.Value,
                Fecha = DateTime.Now,
                Observaciones = txtObservaciones.Text.Trim()
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e){
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
