using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReporteCuentasPorCobrar : Form{
        private ReporteCuentasPorCobrarServicio servicio;
        public FormReporteCuentasPorCobrar(){
            InitializeComponent();
            servicio = new ReporteCuentasPorCobrarServicio();
            btnConsultar.Click += btnConsultar_Click;
            btnVolver.Click += btnVolver_Click;
            CargarReporte();
        }
        private void CargarReporte(){
            dgvReporte.DataSource = servicio.ObtenerReporte();
            dgvReporte.Columns["IdContratacion"].HeaderText = "N.º de contratación";
            dgvReporte.Columns["Cliente"].HeaderText = "Cliente";
            dgvReporte.Columns["ImporteTotalContratado"].HeaderText = "Importe total contratado";
            dgvReporte.Columns["PagosRegistrados"].HeaderText = "Pagos registrados";
            dgvReporte.Columns["SaldoPendiente"].HeaderText = "Saldo pendiente";
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewRow fila in dgvReporte.Rows){
                decimal importe = Convert.ToDecimal(fila.Cells["ImporteTotalContratado"].Value);
                decimal pagos = Convert.ToDecimal(fila.Cells["PagosRegistrados"].Value);
                if (importe == 0 && pagos > 0){
                    fila.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }
        private void btnConsultar_Click(object sender, EventArgs e){
            CargarReporte();
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}
