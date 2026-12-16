namespace Presentacion
{
    partial class FormPreparacion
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
            lblContratacion = new Label();
            lblFecha = new Label();
            lblEstado = new Label();
            cmbContratacion = new ComboBox();
            dtpFecha = new DateTimePicker();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            dgvPreparaciones = new DataGridView();
            btnVolver = new Button();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            lblTitulo = new Label();
            cmbEstado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvPreparaciones).BeginInit();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.Location = new Point(12, 64);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(101, 20);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratacion:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(12, 123);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(53, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(267, 64);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(58, 20);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Estado:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(12, 87);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(233, 23);
            cmbContratacion.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(12, 146);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(233, 23);
            dtpFecha.TabIndex = 4;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservaciones.Location = new Point(267, 123);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(113, 20);
            lblObservaciones.TabIndex = 6;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(267, 146);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(232, 72);
            txtObservaciones.TabIndex = 7;
            // 
            // dgvPreparaciones
            // 
            dgvPreparaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreparaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPreparaciones.Location = new Point(12, 273);
            dgvPreparaciones.Name = "dgvPreparaciones";
            dgvPreparaciones.Size = new Size(487, 150);
            dgvPreparaciones.TabIndex = 8;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(401, 20);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(82, 29);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(251, 226);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 25;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(58, 226);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 26;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(29, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(366, 37);
            lblTitulo.TabIndex = 27;
            lblTitulo.Text = "GESTION DE PREPARACION";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(267, 87);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(232, 23);
            cmbEstado.TabIndex = 28;
            // 
            // FormPreparacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(513, 435);
            Controls.Add(cmbEstado);
            Controls.Add(lblTitulo);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnVolver);
            Controls.Add(dgvPreparaciones);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(dtpFecha);
            Controls.Add(cmbContratacion);
            Controls.Add(lblEstado);
            Controls.Add(lblFecha);
            Controls.Add(lblContratacion);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPreparacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormPreparacion";
            ((System.ComponentModel.ISupportInitialize)dgvPreparaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Label lblFecha;
        private Label lblEstado;
        private ComboBox cmbContratacion;
        private DateTimePicker dtpFecha;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private DataGridView dgvPreparaciones;
        private Button btnVolver;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Label lblTitulo;
        private ComboBox cmbEstado;
    }
}