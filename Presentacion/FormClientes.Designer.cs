using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FormClientes
    {
        private IContainer components = null;
        protected override void Dispose(bool disposing)
        {
        if (disposing && (components != null))
        {
          components.Dispose();
        }
         base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTipo = new Label();
            cmbTipoCliente = new ComboBox();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblRazonSocial = new Label();
            txtRazonSocial = new TextBox();
            lblRUT = new Label();
            txtRUT = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            btnRegistrar = new Button();
            btnDesactivar = new Button();
            btnModificar = new Button();
            btnLimpiar = new Button();
            dgvClientes = new DataGridView();
            ((ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 19);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 20;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(83, 16);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(130, 23);
            txtNombre.TabIndex = 19;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(272, 19);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(84, 15);
            lblTipo.TabIndex = 18;
            lblTipo.Text = "Tipo de cliente";
            // 
            // cmbTipoCliente
            // 
            cmbTipoCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCliente.FormattingEnabled = true;
            cmbTipoCliente.Location = new Point(362, 16);
            cmbTipoCliente.Name = "cmbTipoCliente";
            cmbTipoCliente.Size = new Size(150, 23);
            cmbTipoCliente.TabIndex = 17;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(12, 137);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(70, 15);
            lblDocumento.TabIndex = 16;
            lblDocumento.Text = "Documento";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(88, 134);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(130, 23);
            txtDocumento.TabIndex = 15;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Location = new Point(272, 95);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(72, 15);
            lblRazonSocial.TabIndex = 14;
            lblRazonSocial.Text = "Razón social";
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Location = new Point(352, 134);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.Size = new Size(150, 23);
            txtRazonSocial.TabIndex = 13;
            // 
            // lblRUT
            // 
            lblRUT.AutoSize = true;
            lblRUT.Location = new Point(282, 137);
            lblRUT.Name = "lblRUT";
            lblRUT.Size = new Size(28, 15);
            lblRUT.TabIndex = 12;
            lblRUT.Text = "RUT";
            // 
            // txtRUT
            // 
            txtRUT.Location = new Point(362, 92);
            txtRUT.Name = "txtRUT";
            txtRUT.Size = new Size(130, 23);
            txtRUT.TabIndex = 11;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(272, 56);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 10;
            lblDireccion.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(362, 53);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(150, 23);
            txtDireccion.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 61);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(63, 58);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(130, 23);
            txtEmail.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(70, 95);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(150, 23);
            txtTelefono.TabIndex = 6;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(12, 100);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(52, 15);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(113, 182);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 30);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(282, 239);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(100, 30);
            btnDesactivar.TabIndex = 3;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(282, 182);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 30);
            btnModificar.TabIndex = 2;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(113, 239);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(100, 30);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(12, 290);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(500, 150);
            dgvClientes.TabIndex = 0;
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 460);
            Controls.Add(dgvClientes);
            Controls.Add(btnLimpiar);
            Controls.Add(btnModificar);
            Controls.Add(btnDesactivar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(txtRUT);
            Controls.Add(lblRUT);
            Controls.Add(txtRazonSocial);
            Controls.Add(lblRazonSocial);
            Controls.Add(txtDocumento);
            Controls.Add(lblDocumento);
            Controls.Add(cmbTipoCliente);
            Controls.Add(lblTipo);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Name = "FormClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de clientes";
            ((ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTipo;
        private ComboBox cmbTipoCliente;
        private Label lblDocumento;
        private TextBox txtDocumento;
        private Label lblRazonSocial;
        private TextBox txtRazonSocial;
        private Label lblRUT;
        private TextBox txtRUT;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblEmail;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private Label lblTelefono;
        private Button btnRegistrar;
        private Button btnDesactivar;
        private Button btnModificar;
        private Button btnLimpiar;
        private DataGridView dgvClientes;
    }
}
