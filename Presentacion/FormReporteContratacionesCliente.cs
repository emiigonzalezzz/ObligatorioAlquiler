using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReporteContratacionesCliente : Form{
        private ReporteContratacionesClienteServicio servicio;
        public FormReporteContratacionesCliente(){
            InitializeComponent();
            servicio = new ReporteContratacionesClienteServicio();
            btnConsultar.Click += btnConsultar_Click;
            btnVolver.Click += btnVolver_Click;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnConsultar_Click(object sender, EventArgs e){
            try{
                if (dtpFechaInicio.Value.Date > dtpFechaFin.Value.Date){
                    MessageBox.Show("La fecha de inicio no puede ser posterior a la fecha de fin.");
                    return;
                }
                dgvReporte.DataSource = servicio.ObtenerReporte(
                    dtpFechaInicio.Value.Date,
                    dtpFechaFin.Value.Date
                );
                if (dgvReporte.Columns.Count > 0){
                    dgvReporte.Columns["Cliente"].HeaderText = "Cliente";
                    dgvReporte.Columns["CantidadContrataciones"].HeaderText = "Cantidad de contrataciones";
                    dgvReporte.Columns["ImporteTotalContratado"].HeaderText = "Importe total contratado";
                }
            }
            catch (Exception ex){
                MessageBox.Show("Error al consultar el reporte: " + ex.Message);
            }
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}
