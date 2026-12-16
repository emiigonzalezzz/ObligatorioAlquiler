using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReporteDisponibilidad : Form{
        private ReporteDisponibilidadEquipamientoServicio servicio;
        public FormReporteDisponibilidad(){
            InitializeComponent();
            servicio = new ReporteDisponibilidadEquipamientoServicio();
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
                    dgvReporte.Columns["Deposito"].HeaderText = "Depósito";
                    dgvReporte.Columns["TipoEquipamiento"].HeaderText = "Tipo de equipamiento";
                    dgvReporte.Columns["CantidadTotal"].HeaderText = "Cantidad total";
                    dgvReporte.Columns["CantidadComprometida"].HeaderText = "Cantidad comprometida";
                    dgvReporte.Columns["CantidadDisponible"].HeaderText = "Cantidad disponible";
                }
            }
            catch (Exception ex){
                MessageBox.Show("Error al consultar el reporte: " + ex.Message);
            }
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
