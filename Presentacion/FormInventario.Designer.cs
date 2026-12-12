namespace Presentacion
{
    partial class FormInventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblDeposito = new Label();
            cmbDeposito = new ComboBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            btnCambiarEstado = new Button();
            dgvInventario = new DataGridView();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            button1 = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(239, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(307, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTION DE INVENTARIO";
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeposito.Location = new Point(27, 53);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(81, 21);
            lblDeposito.TabIndex = 1;
            lblDeposito.Text = "Deposito:";
            // 
            // cmbDeposito
            // 
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FormattingEnabled = true;
            cmbDeposito.Location = new Point(114, 55);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.Size = new Size(585, 23);
            cmbDeposito.TabIndex = 2;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipo.Location = new Point(27, 99);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(176, 21);
            lblTipo.TabIndex = 3;
            lblTipo.Text = "Tipo de equipamiento:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(209, 101);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(490, 23);
            cmbTipo.TabIndex = 4;
            // 
            // btnCambiarEstado
            // 
            btnCambiarEstado.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCambiarEstado.Location = new Point(705, 310);
            btnCambiarEstado.Name = "btnCambiarEstado";
            btnCambiarEstado.Size = new Size(128, 32);
            btnCambiarEstado.TabIndex = 5;
            btnCambiarEstado.Text = "Cambiar estado";
            btnCambiarEstado.UseVisualStyleBackColor = true;
            // 
            // dgvInventario
            // 
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.AllowUserToDeleteRows = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Location = new Point(27, 140);
            dgvInventario.MultiSelect = false;
            dgvInventario.Name = "dgvInventario";
            dgvInventario.ReadOnly = true;
            dgvInventario.RowHeadersVisible = false;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.Size = new Size(672, 156);
            dgvInventario.TabIndex = 6;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(27, 310);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(116, 21);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Nuevo estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(149, 312);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(550, 23);
            cmbEstado.TabIndex = 8;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(27, 358);
            button1.Name = "button1";
            button1.Size = new Size(116, 32);
            button1.TabIndex = 9;
            button1.Text = "Actualizar";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(705, 367);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(128, 32);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // FormInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 411);
            Controls.Add(btnVolver);
            Controls.Add(button1);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(dgvInventario);
            Controls.Add(btnCambiarEstado);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(cmbDeposito);
            Controls.Add(lblDeposito);
            Controls.Add(lblTitulo);
            Name = "FormInventario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de inventario";
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblDeposito;
        private ComboBox cmbDeposito;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Button btnCambiarEstado;
        private DataGridView dgvInventario;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button button1;
        private Button btnVolver;
    }
}