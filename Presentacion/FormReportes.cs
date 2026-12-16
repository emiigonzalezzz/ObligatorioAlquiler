using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion{
    public partial class FormReportes : Form{
        public FormReportes(){
            InitializeComponent();
        }
        private void btnEquipamientoMasAlquilado_Click(object sender, EventArgs e){
            FormReporteEquipamientoMasAlquilado formulario = new FormReporteEquipamientoMasAlquilado();
            formulario.ShowDialog();
        }
        private void btnDisponibilidad_Click(object sender, EventArgs e){
            FormReporteDisponibilidad formulario = new FormReporteDisponibilidad();
            formulario.ShowDialog();
        }

        private void btnContratacionesCliente_Click(object sender, EventArgs e){
            FormReporteContratacionesCliente formulario = new FormReporteContratacionesCliente();
            formulario.ShowDialog();
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }

        private void btnIncidencias_Click(object sender, EventArgs e){
            FormReporteIncidenciasDevoluciones formulario = new FormReporteIncidenciasDevoluciones();
            formulario.ShowDialog();
        }
        private void btnCuentasPorCobrar_Click(object sender, EventArgs e){
            FormReporteCuentasPorCobrar formulario = new FormReporteCuentasPorCobrar();
            formulario.ShowDialog();
        }
    }
}
