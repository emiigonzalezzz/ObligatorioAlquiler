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
    public partial class FormClientes : Form
    {
        private IClienteServicio servicio;
        private Cliente clienteSeleccionado;

        public FormClientes()
        {
            InitializeComponent();

            servicio = new ClienteServicio();

            cmbTipoCliente.Items.Clear();
            cmbTipoCliente.Items.Add("Particular");
            cmbTipoCliente.Items.Add("Empresa");
            cmbTipoCliente.Items.Add("Organización");

            cmbTipoCliente.SelectedIndexChanged += cmbTipoCliente_SelectedIndexChanged;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;

            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            cmbTipoCliente.SelectedIndex = 0;

            ConfigurarTabla();
            ActualizarTabla();
        }

        private void ConfigurarTabla()
        {
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AllowUserToAddRows = false;
        }

        private void ActualizarTabla()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = servicio.Listar();

            if (dgvClientes.Columns["IdCliente"] != null)
                dgvClientes.Columns["IdCliente"].HeaderText = "ID";

            if (dgvClientes.Columns["Nombre"] != null)
                dgvClientes.Columns["Nombre"].HeaderText = "Nombre";

            if (dgvClientes.Columns["TipoCliente"] != null)
                dgvClientes.Columns["TipoCliente"].HeaderText = "Tipo";

            if (dgvClientes.Columns["Documento"] != null)
                dgvClientes.Columns["Documento"].HeaderText = "Documento";

            if (dgvClientes.Columns["RazonSocial"] != null)
                dgvClientes.Columns["RazonSocial"].HeaderText = "Razón social";

            if (dgvClientes.Columns["RUT"] != null)
                dgvClientes.Columns["RUT"].HeaderText = "RUT";

            if (dgvClientes.Columns["Direccion"] != null)
                dgvClientes.Columns["Direccion"].HeaderText = "Dirección";

            if (dgvClientes.Columns["Email"] != null)
                dgvClientes.Columns["Email"].HeaderText = "Email";

            if (dgvClientes.Columns["Telefono"] != null)
                dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";

            if (dgvClientes.Columns["Activo"] != null)
                dgvClientes.Columns["Activo"].Visible = false;
        }

        private void cmbTipoCliente_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            string tipo = cmbTipoCliente.Text;

            lblDocumento.Visible = tipo == "Particular";
            txtDocumento.Visible = tipo == "Particular";

            lblRazonSocial.Visible = tipo == "Empresa";
            txtRazonSocial.Visible = tipo == "Empresa";

            lblRUT.Visible = tipo == "Empresa";
            txtRUT.Visible = tipo == "Empresa";
        }

        private Cliente ObtenerDatosFormulario()
        {
            return new Cliente
            {
                Nombre = txtNombre.Text.Trim(),
                TipoCliente = cmbTipoCliente.Text,
                Documento = txtDocumento.Text.Trim(),
                RazonSocial = txtRazonSocial.Text.Trim(),
                RUT = txtRUT.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Activo = true
            };
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = ObtenerDatosFormulario();

                int id = servicio.Registrar(cliente);

                MessageBox.Show(
                    "Cliente registrado correctamente. ID: " + id,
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
                if (clienteSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un cliente de la tabla.");
                    return;
                }

                Cliente cliente = ObtenerDatosFormulario();
                cliente.IdCliente = clienteSeleccionado.IdCliente;

                servicio.Modificar(cliente);

                MessageBox.Show("Cliente modificado correctamente.");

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

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un cliente de la tabla.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea desactivar este cliente?",
                    "Confirmar desactivación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    servicio.Desactivar(clienteSeleccionado.IdCliente);

                    MessageBox.Show("Cliente desactivado correctamente.");

                    ActualizarTabla();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al desactivar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null ||
                dgvClientes.CurrentRow.DataBoundItem == null)
                return;

            clienteSeleccionado =
                dgvClientes.CurrentRow.DataBoundItem as Cliente;

            if (clienteSeleccionado == null)
                return;

            txtNombre.Text = clienteSeleccionado.Nombre;
            txtDocumento.Text = clienteSeleccionado.Documento;
            txtRazonSocial.Text = clienteSeleccionado.RazonSocial;
            txtRUT.Text = clienteSeleccionado.RUT;
            txtDireccion.Text = clienteSeleccionado.Direccion;
            txtEmail.Text = clienteSeleccionado.Email;
            txtTelefono.Text = clienteSeleccionado.Telefono;

            cmbTipoCliente.SelectedItem =
                clienteSeleccionado.TipoCliente;

            if (cmbTipoCliente.SelectedIndex == -1 &&
                clienteSeleccionado.TipoCliente == "Organizacion")
            {
                cmbTipoCliente.SelectedItem = "Organización";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            clienteSeleccionado = null;

            txtNombre.Clear();
            txtDocumento.Clear();
            txtRazonSocial.Clear();
            txtRUT.Clear();
            txtDireccion.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();

            cmbTipoCliente.SelectedIndex = 0;

            dgvClientes.ClearSelection();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
