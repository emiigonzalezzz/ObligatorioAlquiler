namespace Presentacion
{
    partial class FormSolicitudes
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
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblObservaciones = new Label();
            lblFechaSolicitud = new Label();
            dtpFechaSolicitud = new DateTimePicker();
            txtObservaciones = new TextBox();
            dgvSolicitudes = new DataGridView();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnVolver = new Button();
            btnSolicitudes = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.Location = new Point(41, 68);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(61, 20);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(41, 91);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(689, 23);
            cmbCliente.TabIndex = 1;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservaciones.Location = new Point(41, 189);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(115, 20);
            lblObservaciones.TabIndex = 2;
            lblObservaciones.Text = "Observaciones:";
            // 
            // lblFechaSolicitud
            // 
            lblFechaSolicitud.AutoSize = true;
            lblFechaSolicitud.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaSolicitud.Location = new Point(41, 127);
            lblFechaSolicitud.Name = "lblFechaSolicitud";
            lblFechaSolicitud.Size = new Size(137, 20);
            lblFechaSolicitud.TabIndex = 3;
            lblFechaSolicitud.Text = "Fecha de solicitud:";
            // 
            // dtpFechaSolicitud
            // 
            dtpFechaSolicitud.Location = new Point(41, 150);
            dtpFechaSolicitud.Name = "dtpFechaSolicitud";
            dtpFechaSolicitud.Size = new Size(689, 23);
            dtpFechaSolicitud.TabIndex = 4;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(41, 212);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(689, 23);
            txtObservaciones.TabIndex = 5;
            // 
            // dgvSolicitudes
            // 
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitudes.Location = new Point(12, 288);
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.Size = new Size(718, 150);
            dgvSolicitudes.TabIndex = 6;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(152, 247);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(167, 35);
            btnRegistrar.TabIndex = 7;
            btnRegistrar.Text = "Registrar solicitud";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(447, 247);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(167, 35);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(602, 14);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(128, 32);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnSolicitudes
            // 
            btnSolicitudes.AutoSize = true;
            btnSolicitudes.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSolicitudes.Location = new Point(194, 14);
            btnSolicitudes.Name = "btnSolicitudes";
            btnSolicitudes.Size = new Size(348, 37);
            btnSolicitudes.TabIndex = 25;
            btnSolicitudes.Text = "GESTION DE SOLICITUDES";
            // 
            // FormSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 450);
            Controls.Add(btnSolicitudes);
            Controls.Add(btnVolver);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvSolicitudes);
            Controls.Add(txtObservaciones);
            Controls.Add(dtpFechaSolicitud);
            Controls.Add(lblFechaSolicitud);
            Controls.Add(lblObservaciones);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSolicitudes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormSolicitudes";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private ComboBox cmbCliente;
        private Label lblObservaciones;
        private Label lblFechaSolicitud;
        private DateTimePicker dtpFechaSolicitud;
        private TextBox txtObservaciones;
        private DataGridView dgvSolicitudes;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private Button btnVolver;
        private Label btnSolicitudes;
    }
}