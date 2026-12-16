using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReporteIncidenciasDevoluciones : Form{
        private ReporteIncidenciasDevolucionesServicio servicio;
        public FormReporteIncidenciasDevoluciones(){
            InitializeComponent();
            servicio = new ReporteIncidenciasDevolucionesServicio();
            btnConsultar.Click += btnConsultar_Click;
            btnVolver.Click += btnVolver_Click;
            CargarReporte();
        }
        private void CargarReporte(){
            dgvReporte.DataSource = servicio.ObtenerReporte();
            dgvReporte.Columns["Equipamiento"].HeaderText = "Equipamiento";
            dgvReporte.Columns["CantidadDevolucionesConIncidencias"].HeaderText = "Cantidad de devoluciones con incidencias";
            dgvReporte.Columns["TipoIncidencia"].HeaderText = "Tipo de incidencia";
            dgvReporte.Columns["CargosAdicionales"].HeaderText = "Cargos adicionales";
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnConsultar_Click(object sender, EventArgs e){
            CargarReporte();
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}
