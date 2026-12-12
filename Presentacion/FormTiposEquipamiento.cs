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
    public partial class FormTiposEquipamiento : Form
    {
        private ITipoEquipamientoServicio servicio;
        private int idSeleccionado = 0;
        public FormTiposEquipamiento()
        {
            InitializeComponent();
            servicio = new TipoEquipamientoServicio();
            dgvTipos.ReadOnly = true;
            dgvTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTipos.MultiSelect = false;
            dgvTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTipos.AllowUserToAddRows = false;
            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvTipos.CellClick += dgvTipos_CellClick;
            CargarTipos();
        }
        private void CargarTipos()
        {
            try
            {
                dgvTipos.DataSource = null;
                dgvTipos.DataSource = servicio.Listar();
                if (dgvTipos.Columns["IdTipoEquipamiento"] != null)
                    dgvTipos.Columns["IdTipoEquipamiento"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los tipos: " + ex.Message);
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                TipoEquipamiento tipo = new TipoEquipamiento
                {
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim()
                };
                servicio.Registrar(tipo);
                MessageBox.Show("Tipo de equipamiento registrado correctamente.");
                LimpiarCampos();
                CargarTipos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un tipo de equipamiento de la lista.");
                    return;
                }
                TipoEquipamiento tipo = new TipoEquipamiento
                {
                    IdTipoEquipamiento = idSeleccionado,
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim()
                };
                servicio.Modificar(tipo);
                MessageBox.Show("Tipo de equipamiento modificado correctamente.");
                LimpiarCampos();
                CargarTipos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private void dgvTipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvTipos.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(
                fila.Cells["IdTipoEquipamiento"].Value);
                txtNombre.Text = Convert.ToString(
                fila.Cells["Nombre"].Value);
                txtDescripcion.Text = Convert.ToString(
                fila.Cells["Descripcion"].Value);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            idSeleccionado = 0;
            dgvTipos.ClearSelection();
            txtNombre.Focus();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
