using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Entidades;
using Negocio;
namespace Presentacion
{
    public partial class FormDepositos : Form
    {
        private IDepositoServicio servicio;
        private Deposito depositoSeleccionado;

        public FormDepositos()
        {
            InitializeComponent();

            servicio = new DepositoServicio();

            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvDepositos.SelectionChanged += dgvDepositos_SelectionChanged;

            ConfigurarTabla();
            ActualizarTabla();
        }

        private void ConfigurarTabla()
        {
            dgvDepositos.ReadOnly = true;
            dgvDepositos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDepositos.MultiSelect = false;
            dgvDepositos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDepositos.AllowUserToAddRows = false;
        }

        private void ActualizarTabla()
        {
            dgvDepositos.DataSource = null;
            dgvDepositos.DataSource = servicio.Listar();

            if (dgvDepositos.Columns["IdDeposito"] != null)
                dgvDepositos.Columns["IdDeposito"].HeaderText = "ID";

            if (dgvDepositos.Columns["Nombre"] != null)
                dgvDepositos.Columns["Nombre"].HeaderText = "Nombre";

            if (dgvDepositos.Columns["Direccion"] != null)
                dgvDepositos.Columns["Direccion"].HeaderText = "Dirección";
        }

        private Deposito ObtenerDatosFormulario()
        {
            return new Deposito
            {
                Nombre = txtNombre.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Deposito deposito = ObtenerDatosFormulario();

                int id = servicio.Registrar(deposito);

                MessageBox.Show(
                    "Depósito registrado correctamente. ID: " + id,
                    "Registro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ActualizarTabla();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al registrar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (depositoSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un depósito de la tabla.");
                    return;
                }

                Deposito deposito = ObtenerDatosFormulario();

                deposito.IdDeposito = depositoSeleccionado.IdDeposito;

                servicio.Modificar(deposito);

                MessageBox.Show("Depósito modificado correctamente.");

                ActualizarTabla();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al modificar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvDepositos_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvDepositos.CurrentRow == null ||
                dgvDepositos.CurrentRow.DataBoundItem == null)
                return;

            depositoSeleccionado =
                dgvDepositos.CurrentRow.DataBoundItem as Deposito;

            if (depositoSeleccionado == null)
                return;

            txtNombre.Text = depositoSeleccionado.Nombre;
            txtDireccion.Text = depositoSeleccionado.Direccion;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            depositoSeleccionado = null;

            txtNombre.Clear();
            txtDireccion.Clear();

            dgvDepositos.ClearSelection();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
