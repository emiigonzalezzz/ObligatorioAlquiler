namespace Presentacion
{
    partial class FormDetalleSolicitud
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
            lblSolicitud = new Label();
            lblTipoEquipamiento = new Label();
            lblCantidad = new Label();
            cmbSolicitud = new ComboBox();
            cmbTipoEquipamiento = new ComboBox();
            nudCantidad = new NumericUpDown();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            dgvDetalles = new DataGridView();
            btnVolver = new Button();
            lblTitulo = new Label();
            btnLimpiar = new Button();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblSolicitud
            // 
            lblSolicitud.AutoSize = true;
            lblSolicitud.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSolicitud.Location = new Point(36, 63);
            lblSolicitud.Margin = new Padding(4, 0, 4, 0);
            lblSolicitud.Name = "lblSolicitud";
            lblSolicitud.Size = new Size(72, 20);
            lblSolicitud.TabIndex = 22;
            lblSolicitud.Text = "Solicitud:";
            // 
            // lblTipoEquipamiento
            // 
            lblTipoEquipamiento.AutoSize = true;
            lblTipoEquipamiento.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoEquipamiento.Location = new Point(36, 112);
            lblTipoEquipamiento.Margin = new Padding(4, 0, 4, 0);
            lblTipoEquipamiento.Name = "lblTipoEquipamiento";
            lblTipoEquipamiento.Size = new Size(163, 20);
            lblTipoEquipamiento.TabIndex = 23;
            lblTipoEquipamiento.Text = "Tipo de equipamiento:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(310, 63);
            lblCantidad.Margin = new Padding(4, 0, 4, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(74, 20);
            lblCantidad.TabIndex = 24;
            lblCantidad.Text = "Cantidad:";
            // 
            // cmbSolicitud
            // 
            cmbSolicitud.FormattingEnabled = true;
            cmbSolicitud.Location = new Point(36, 86);
            cmbSolicitud.Name = "cmbSolicitud";
            cmbSolicitud.Size = new Size(248, 23);
            cmbSolicitud.TabIndex = 25;
            // 
            // cmbTipoEquipamiento
            // 
            cmbTipoEquipamiento.FormattingEnabled = true;
            cmbTipoEquipamiento.Location = new Point(36, 135);
            cmbTipoEquipamiento.Name = "cmbTipoEquipamiento";
            cmbTipoEquipamiento.Size = new Size(248, 23);
            cmbTipoEquipamiento.TabIndex = 26;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(310, 87);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(248, 23);
            nudCantidad.TabIndex = 27;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservaciones.Location = new Point(310, 113);
            lblObservaciones.Margin = new Padding(4, 0, 4, 0);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(113, 20);
            lblObservaciones.TabIndex = 28;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(310, 135);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(248, 23);
            txtObservaciones.TabIndex = 29;
            // 
            // dgvDetalles
            // 
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(36, 212);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.Size = new Size(522, 129);
            dgvDetalles.TabIndex = 30;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(559, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(128, 32);
            btnVolver.TabIndex = 31;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(90, 12);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(435, 37);
            lblTitulo.TabIndex = 32;
            lblTitulo.Text = "GESTION DE DETALLE SOLICITUD";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(364, 165);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 33;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(90, 165);
            btnAgregar.Margin = new Padding(4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(129, 40);
            btnAgregar.TabIndex = 34;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FormDetalleSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(699, 351);
            Controls.Add(btnAgregar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblTitulo);
            Controls.Add(btnVolver);
            Controls.Add(dgvDetalles);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(nudCantidad);
            Controls.Add(cmbTipoEquipamiento);
            Controls.Add(cmbSolicitud);
            Controls.Add(lblCantidad);
            Controls.Add(lblTipoEquipamiento);
            Controls.Add(lblSolicitud);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDetalleSolicitud";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormDetalleSolicitud";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSolicitud;
        private Label lblTipoEquipamiento;
        private Label lblCantidad;
        private ComboBox cmbSolicitud;
        private ComboBox cmbTipoEquipamiento;
        private NumericUpDown nudCantidad;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private DataGridView dgvDetalles;
        private Button btnVolver;
        private Label lblTitulo;
        private Button btnLimpiar;
        private Button btnAgregar;
    }
}