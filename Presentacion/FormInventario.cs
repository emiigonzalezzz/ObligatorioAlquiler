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
    public partial class FormInventario : Form
    {
        private IInventarioServicio servicio;
        private bool cargandoDesplegables = false;
        public FormInventario()
        {
            InitializeComponent();
            servicio = new InventarioServicio();
            CargarDesplegables();
            CargarInventario();
        }
        private void CargarDesplegables()
        {
            cargandoDesplegables = true;
            try
            {
                TipoEquipamientoServicio servicioTipos = new TipoEquipamientoServicio();
                cmbTipo.DisplayMember = "Nombre";
                cmbTipo.ValueMember = "IdTipoEquipamiento";
                cmbTipo.DataSource = servicioTipos.Listar();
                DepositoServicio servicioDepositos = new DepositoServicio();
                cmbDeposito.DisplayMember = "Nombre";
                cmbDeposito.ValueMember = "IdDeposito";
                cmbDeposito.DataSource = servicioDepositos.Listar();
                cmbEstado.Items.Clear();
                cmbEstado.Items.Add("Disponible");
                cmbEstado.Items.Add("Reservado");
                cmbEstado.Items.Add("En preparación");
                cmbEstado.Items.Add("Alquilado");
                cmbEstado.Items.Add("En mantenimiento");
                cmbEstado.Items.Add("Fuera de servicio");
                cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
            finally
            {
                cargandoDesplegables = false;
            }
        }
        private void CargarInventario()
        {
            try
            {
                int? idDeposito = null;
                int? idTipo = null;
                if (cmbDeposito.SelectedValue != null)
                    idDeposito = Convert.ToInt32(cmbDeposito.SelectedValue);
                if (cmbTipo.SelectedValue != null)
                    idTipo = Convert.ToInt32(cmbTipo.SelectedValue);
                dgvInventario.DataSource = servicio.Listar(idDeposito, idTipo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el inventario: " + ex.Message);
            }
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarInventario();
        }
        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvInventario.CurrentRow == null)
                {
                    MessageBox.Show("Debe seleccionar un equipamiento.");
                    return;
                }
                Inventario item = dgvInventario.CurrentRow.DataBoundItem as Inventario;
                if (item == null)
                    return;
                if (cmbEstado.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un estado.");
                    return;
                }
                string estado = cmbEstado.SelectedItem.ToString();
                servicio.CambiarEstado(item.IdEquipamiento, estado);
                MessageBox.Show("Estado actualizado correctamente.");
                CargarInventario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message);
            }
        }
        private void cmbDeposito_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDesplegables)
                return;
            CargarInventario();

        }
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDesplegables)
                return;
            CargarInventario();
        }
        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
    }
}

