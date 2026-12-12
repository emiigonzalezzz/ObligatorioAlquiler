using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormInventario : Form
    {
        private IInventarioServicio servicio;
        public FormInventario()
        {
            InitializeComponent();
            servicio = new InventarioServicio();
            CargarDesplegables();
            CargarInventario();
        }
        private void CargarDesplegables()
        {
            try
            {
                TipoEquipamientoServicio servicioTipos = new TipoEquipamientoServicio();
                cmbTipo.DataSource = servicioTipos.Listar();
                cmbTipo.DisplayMember = "Nombre";
                cmbTipo.ValueMember = "IdTipoEquipamiento";
                DepositoServicio servicioDepositos = new DepositoServicio();
                cmbDeposito.DataSource = servicioDepositos.Listar();
                cmbDeposito.DisplayMember = "Nombre";
                cmbDeposito.ValueMember = "IdDeposito";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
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
            CargarInventario();
        }
    }
}

