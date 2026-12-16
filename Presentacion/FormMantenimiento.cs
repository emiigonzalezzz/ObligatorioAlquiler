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
    public partial class FormMantenimiento : Form{
        private MantenimientoServicio servicio = new MantenimientoServicio();
        private EquipamientoServicio servicioEquipamiento = new EquipamientoServicio();
        private InventarioServicio servicioInventario = new InventarioServicio();
        public FormMantenimiento(){
            InitializeComponent();
            CargarEquipamiento();
            CargarTiposMantenimiento();
            CargarMantenimientos();
            CargarEstadosFinales();
        }
        private void CargarEquipamiento(){
            cmbEquipamiento.DataSource = servicioEquipamiento.Listar();
            cmbEquipamiento.DisplayMember = "Nombre";
            cmbEquipamiento.ValueMember = "IdEquipamiento";
            cmbEquipamiento.SelectedIndex = -1;
        }
        private void CargarTiposMantenimiento(){
            cmbTipoMantenimiento.Items.Clear();
            cmbTipoMantenimiento.Items.Add("Preventivo");
            cmbTipoMantenimiento.Items.Add("Correctivo");
            cmbTipoMantenimiento.Items.Add("Predictivo");
            cmbTipoMantenimiento.SelectedIndex = -1;
        }
        private void CargarMantenimientos(){
            dgvMantenimientos.DataSource = null;
            dgvMantenimientos.DataSource = servicio.Listar();
        }
        private void CargarEstadosFinales(){
            cmbEstadoFinal.Items.Clear();
            cmbEstadoFinal.Items.Add("Disponible");
            cmbEstadoFinal.Items.Add("Fuera de servicio");
            cmbEstadoFinal.SelectedIndex = -1;
        }
        private void btnRegistrar_Click(object sender, EventArgs e){
            try{
                Mantenimiento mantenimiento = new Mantenimiento();
                mantenimiento.Fecha = dtpFecha.Value.Date;
                mantenimiento.Motivo = txtMotivo.Text;
                mantenimiento.TipoMantenimiento = cmbTipoMantenimiento.Text;
                mantenimiento.Resultado = string.IsNullOrWhiteSpace(txtResultado.Text) ? null : txtResultado.Text;
                mantenimiento.Costo = nudCosto.Value;
                mantenimiento.IdEquipamiento = Convert.ToInt32(cmbEquipamiento.SelectedValue);
                servicio.Agregar(mantenimiento);
                servicioInventario.CambiarEstado(mantenimiento.IdEquipamiento, "En mantenimiento"
);
                MessageBox.Show("Mantenimiento registrado correctamente.");
                CargarMantenimientos();
            }
            catch (Exception ex){
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e){
            cmbEquipamiento.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtMotivo.Clear();
            cmbTipoMantenimiento.SelectedIndex = -1;
            txtResultado.Clear();
            nudCosto.Value = 0;
        }

        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }

        private void btnFinalizar_Click(object sender, EventArgs e){
            try{
                if (dgvMantenimientos.CurrentRow == null)throw new Exception("Debe seleccionar un mantenimiento de la grilla.");
                if (cmbEstadoFinal.SelectedIndex == -1)throw new Exception("Debe seleccionar el estado final.");
                Mantenimiento mantenimiento = (Mantenimiento)dgvMantenimientos.CurrentRow.DataBoundItem;
                servicio.Finalizar(
                    mantenimiento.IdMantenimiento,
                    txtResultado.Text,
                    mantenimiento.IdEquipamiento,
                    cmbEstadoFinal.Text
                );
                MessageBox.Show("Mantenimiento finalizado correctamente.");
                CargarMantenimientos();
                cmbEstadoFinal.SelectedIndex = -1;
                txtResultado.Clear();
            }
            catch (Exception ex){
                MessageBox.Show(ex.Message);
            }
        }
    }
}
