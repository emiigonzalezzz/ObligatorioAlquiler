namespace Presentacion
{
    partial class FormMantenimiento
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
            lblEquipamiento = new Label();
            lblFecha = new Label();
            cmbEquipamiento = new ComboBox();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            nudCosto = new NumericUpDown();
            lblCosto = new Label();
            dgvMantenimientos = new DataGridView();
            lblTipoMantenimiento = new Label();
            cmbTipoMantenimiento = new ComboBox();
            lblResultado = new Label();
            lblTitulo = new Label();
            txtResultado = new TextBox();
            btnVolver = new Button();
            dtpFecha = new DateTimePicker();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            btnFinalizar = new Button();
            btnEstadoFinal = new Label();
            cmbEstadoFinal = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).BeginInit();
            SuspendLayout();
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipamiento.Location = new Point(15, 57);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(108, 20);
            lblEquipamiento.TabIndex = 0;
            lblEquipamiento.Text = "Equipamiento:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(196, 115);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(53, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // cmbEquipamiento
            // 
            cmbEquipamiento.FormattingEnabled = true;
            cmbEquipamiento.Location = new Point(15, 80);
            cmbEquipamiento.Name = "cmbEquipamiento";
            cmbEquipamiento.Size = new Size(162, 23);
            cmbEquipamiento.TabIndex = 2;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMotivo.Location = new Point(378, 152);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(62, 20);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(378, 173);
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(193, 52);
            txtMotivo.TabIndex = 5;
            // 
            // nudCosto
            // 
            nudCosto.Location = new Point(198, 81);
            nudCosto.Name = "nudCosto";
            nudCosto.Size = new Size(163, 23);
            nudCosto.TabIndex = 6;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCosto.Location = new Point(198, 58);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(51, 20);
            lblCosto.TabIndex = 7;
            lblCosto.Text = "Costo:";
            // 
            // dgvMantenimientos
            // 
            dgvMantenimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMantenimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMantenimientos.Location = new Point(8, 287);
            dgvMantenimientos.Name = "dgvMantenimientos";
            dgvMantenimientos.Size = new Size(552, 103);
            dgvMantenimientos.TabIndex = 8;
            // 
            // lblTipoMantenimiento
            // 
            lblTipoMantenimiento.AutoSize = true;
            lblTipoMantenimiento.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoMantenimiento.Location = new Point(15, 115);
            lblTipoMantenimiento.Name = "lblTipoMantenimiento";
            lblTipoMantenimiento.Size = new Size(163, 20);
            lblTipoMantenimiento.TabIndex = 9;
            lblTipoMantenimiento.Text = "Tipo de equipamiento:";
            // 
            // cmbTipoMantenimiento
            // 
            cmbTipoMantenimiento.FormattingEnabled = true;
            cmbTipoMantenimiento.Location = new Point(15, 138);
            cmbTipoMantenimiento.Name = "cmbTipoMantenimiento";
            cmbTipoMantenimiento.Size = new Size(162, 23);
            cmbTipoMantenimiento.TabIndex = 10;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(378, 57);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(80, 20);
            lblResultado.TabIndex = 11;
            lblResultado.Text = "Resultado:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(36, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(425, 37);
            lblTitulo.TabIndex = 12;
            lblTitulo.Text = "GESTION DE MANTENIMIENTOS";
            // 
            // txtResultado
            // 
            txtResultado.AcceptsReturn = true;
            txtResultado.Location = new Point(378, 80);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(193, 52);
            txtResultado.TabIndex = 13;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(485, 9);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(89, 37);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(198, 138);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(166, 23);
            dtpFecha.TabIndex = 25;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(431, 240);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 26;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(48, 240);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 27;
            btnRegistrar.Text = "Registrar mantenimiento";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.Location = new Point(196, 240);
            btnFinalizar.Margin = new Padding(4);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(129, 40);
            btnFinalizar.TabIndex = 28;
            btnFinalizar.Text = "Finalizar mantenimiento";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // btnEstadoFinal
            // 
            btnEstadoFinal.AutoSize = true;
            btnEstadoFinal.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEstadoFinal.Location = new Point(100, 172);
            btnEstadoFinal.Name = "btnEstadoFinal";
            btnEstadoFinal.Size = new Size(92, 20);
            btnEstadoFinal.TabIndex = 29;
            btnEstadoFinal.Text = "Estado final:";
            // 
            // cmbEstadoFinal
            // 
            cmbEstadoFinal.FormattingEnabled = true;
            cmbEstadoFinal.Location = new Point(100, 195);
            cmbEstadoFinal.Name = "cmbEstadoFinal";
            cmbEstadoFinal.Size = new Size(162, 23);
            cmbEstadoFinal.TabIndex = 30;
            // 
            // FormMantenimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 398);
            Controls.Add(cmbEstadoFinal);
            Controls.Add(btnEstadoFinal);
            Controls.Add(btnFinalizar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(dtpFecha);
            Controls.Add(btnVolver);
            Controls.Add(txtResultado);
            Controls.Add(lblTitulo);
            Controls.Add(lblResultado);
            Controls.Add(cmbTipoMantenimiento);
            Controls.Add(lblTipoMantenimiento);
            Controls.Add(dgvMantenimientos);
            Controls.Add(lblCosto);
            Controls.Add(nudCosto);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(cmbEquipamiento);
            Controls.Add(lblFecha);
            Controls.Add(lblEquipamiento);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMantenimiento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMantenimiento";
            ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEquipamiento;
        private Label lblFecha;
        private ComboBox cmbEquipamiento;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private NumericUpDown nudCosto;
        private Label lblCosto;
        private DataGridView dgvMantenimientos;
        private Label lblTipoMantenimiento;
        private ComboBox cmbTipoMantenimiento;
        private Label lblResultado;
        private Label lblTitulo;
        private TextBox txtResultado;
        private Button btnVolver;
        private DateTimePicker dtpFecha;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Button btnFinalizar;
        private Label label1;
        private ComboBox comboBox1;
        private Label btnEstadoFinal;
        private ComboBox cmbEstadoFinal;
    }
}