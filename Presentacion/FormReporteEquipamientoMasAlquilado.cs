using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReporteEquipamientoMasAlquilado : Form{
        public FormReporteEquipamientoMasAlquilado(){
            InitializeComponent();
        }
        private void FormReporteEquipamientoMasAlquilado_Load(object sender, EventArgs e){
            ReporteEquipamientoMasAlquiladoServicio servicio = new ReporteEquipamientoMasAlquiladoServicio();
            dgvReporte.DataSource = servicio.ObtenerReporte();
            dgvReporte.Columns["TipoEquipamiento"].HeaderText = "Tipo de equipamiento";
            dgvReporte.Columns["CantidadTotalAlquilada"].HeaderText = "Cantidad total alquilada";
            dgvReporte.Columns["CantidadContrataciones"].HeaderText = "Cantidad de contrataciones";
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}
