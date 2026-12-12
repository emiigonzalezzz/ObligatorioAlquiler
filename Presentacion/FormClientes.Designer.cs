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
            lblDatosCliente = new Label();
            lblTitulo = new Label();
            btnVolver = new Button();
            ((ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 83);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 20;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(15, 107);
            txtNombre.Margin = new Padding(4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(262, 27);
            txtNombre.TabIndex = 19;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(339, 83);
            lblTipo.Margin = new Padding(4, 0, 4, 0);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(113, 20);
            lblTipo.TabIndex = 18;
            lblTipo.Text = "Tipo de cliente:";
            // 
            // cmbTipoCliente
            // 
            cmbTipoCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCliente.FormattingEnabled = true;
            cmbTipoCliente.Location = new Point(339, 106);
            cmbTipoCliente.Margin = new Padding(4);
            cmbTipoCliente.Name = "cmbTipoCliente";
            cmbTipoCliente.Size = new Size(262, 28);
            cmbTipoCliente.TabIndex = 17;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(339, 216);
            lblDocumento.Margin = new Padding(4, 0, 4, 0);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(93, 20);
            lblDocumento.TabIndex = 16;
            lblDocumento.Text = "Documento:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(15, 240);
            txtDocumento.Margin = new Padding(4);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(262, 27);
            txtDocumento.TabIndex = 15;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Location = new Point(658, 83);
            lblRazonSocial.Margin = new Padding(4, 0, 4, 0);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(97, 20);
            lblRazonSocial.TabIndex = 14;
            lblRazonSocial.Text = "Razón social:";
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Location = new Point(658, 107);
            txtRazonSocial.Margin = new Padding(4);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.Size = new Size(262, 27);
            txtRazonSocial.TabIndex = 13;
            // 
            // lblRUT
            // 
            lblRUT.AutoSize = true;
            lblRUT.Location = new Point(658, 153);
            lblRUT.Margin = new Padding(4, 0, 4, 0);
            lblRUT.Name = "lblRUT";
            lblRUT.Size = new Size(41, 20);
            lblRUT.TabIndex = 12;
            lblRUT.Text = "RUT:";
            // 
            // txtRUT
            // 
            txtRUT.Location = new Point(658, 177);
            txtRUT.Margin = new Padding(4);
            txtRUT.Name = "txtRUT";
            txtRUT.Size = new Size(262, 27);
            txtRUT.TabIndex = 11;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(15, 216);
            lblDireccion.Margin = new Padding(4, 0, 4, 0);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(78, 20);
            lblDireccion.TabIndex = 10;
            lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(339, 240);
            txtDireccion.Margin = new Padding(4);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(262, 27);
            txtDireccion.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 153);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(15, 177);
            txtEmail.Margin = new Padding(4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(262, 27);
            txtEmail.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(339, 177);
            txtTelefono.Margin = new Padding(4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(262, 27);
            txtTelefono.TabIndex = 6;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(339, 153);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(72, 20);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(262, 286);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(791, 286);
            btnDesactivar.Margin = new Padding(4);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(129, 40);
            btnDesactivar.TabIndex = 3;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(523, 286);
            btnModificar.Margin = new Padding(4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(129, 40);
            btnModificar.TabIndex = 2;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(15, 286);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(15, 344);
            dgvClientes.Margin = new Padding(4);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(905, 200);
            dgvClientes.TabIndex = 0;
            // 
            // lblDatosCliente
            // 
            lblDatosCliente.AutoSize = true;
            lblDatosCliente.Location = new Point(15, 56);
            lblDatosCliente.Margin = new Padding(4, 0, 4, 0);
            lblDatosCliente.Name = "lblDatosCliente";
            lblDatosCliente.Size = new Size(122, 20);
            lblDatosCliente.TabIndex = 21;
            lblDatosCliente.Text = "Datos del cliente";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(339, 20);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(299, 37);
            lblTitulo.TabIndex = 22;
            lblTitulo.Text = "GESTION DE CLIENTES";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(791, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(128, 32);
            btnVolver.TabIndex = 23;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 548);
            Controls.Add(btnVolver);
            Controls.Add(lblTitulo);
            Controls.Add(lblDatosCliente);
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
            Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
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
        private Label lblDatosCliente;
        private Label lblTitulo;
        private Button btnVolver;
    }
}
