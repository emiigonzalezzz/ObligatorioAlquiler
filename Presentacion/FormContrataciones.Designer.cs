namespace Presentacion
{
    partial class FormContrataciones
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
            lblEstado = new Label();
            lblFechaContratacion = new Label();
            lblFechaInicio = new Label();
            lblFechaFin = new Label();
            cmbSolicitud = new ComboBox();
            dtpFechaContratacion = new DateTimePicker();
            cmbEstado = new ComboBox();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            dgvContrataciones = new DataGridView();
            lblTitulo = new Label();
            btnVolver = new Button();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnCancelar = new Button();
            lblEquipamiento = new Label();
            cmbEquipamiento = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblTarifa = new Label();
            cmbTarifa = new ComboBox();
            btnAgregarDetalle = new Button();
            dgvDetallesContratacion = new DataGridView();
            btnQuitarDetalle = new Button();
            btnSustituirEquipo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesContratacion).BeginInit();
            SuspendLayout();
            // 
            // lblSolicitud
            // 
            lblSolicitud.AutoSize = true;
            lblSolicitud.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSolicitud.Location = new Point(24, 55);
            lblSolicitud.Margin = new Padding(4, 0, 4, 0);
            lblSolicitud.Name = "lblSolicitud";
            lblSolicitud.Size = new Size(72, 20);
            lblSolicitud.TabIndex = 21;
            lblSolicitud.Text = "Solicitud:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(477, 55);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(58, 20);
            lblEstado.TabIndex = 22;
            lblEstado.Text = "Estado:";
            // 
            // lblFechaContratacion
            // 
            lblFechaContratacion.AutoSize = true;
            lblFechaContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaContratacion.Location = new Point(24, 104);
            lblFechaContratacion.Margin = new Padding(4, 0, 4, 0);
            lblFechaContratacion.Name = "lblFechaContratacion";
            lblFechaContratacion.Size = new Size(164, 20);
            lblFechaContratacion.TabIndex = 23;
            lblFechaContratacion.Text = "Fecha de contratacion:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaInicio.Location = new Point(259, 55);
            lblFechaInicio.Margin = new Padding(4, 0, 4, 0);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(132, 20);
            lblFechaInicio.TabIndex = 24;
            lblFechaInicio.Text = "Inicio del alquiler:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaFin.Location = new Point(259, 104);
            lblFechaFin.Margin = new Padding(4, 0, 4, 0);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(116, 20);
            lblFechaFin.TabIndex = 25;
            lblFechaFin.Text = "Fin del alquiler:";
            // 
            // cmbSolicitud
            // 
            cmbSolicitud.FormattingEnabled = true;
            cmbSolicitud.Location = new Point(24, 78);
            cmbSolicitud.Name = "cmbSolicitud";
            cmbSolicitud.Size = new Size(213, 23);
            cmbSolicitud.TabIndex = 26;
            // 
            // dtpFechaContratacion
            // 
            dtpFechaContratacion.Location = new Point(24, 127);
            dtpFechaContratacion.Name = "dtpFechaContratacion";
            dtpFechaContratacion.Size = new Size(213, 23);
            dtpFechaContratacion.TabIndex = 27;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(477, 78);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(157, 23);
            cmbEstado.TabIndex = 28;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(259, 127);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 29;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(259, 78);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 30;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Location = new Point(12, 212);
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.Size = new Size(610, 163);
            dgvContrataciones.TabIndex = 31;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(216, 9);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(417, 37);
            lblTitulo.TabIndex = 32;
            lblTitulo.Text = "GESTION DE CONTRATACIONES";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(835, 9);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(91, 29);
            btnVolver.TabIndex = 33;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(24, 165);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 34;
            btnRegistrar.Text = "Registrar contratacion";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(476, 165);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 35;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(161, 165);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(129, 40);
            btnCancelar.TabIndex = 36;
            btnCancelar.Text = "Cancelar contratacion";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipamiento.Location = new Point(477, 104);
            lblEquipamiento.Margin = new Padding(4, 0, 4, 0);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(108, 20);
            lblEquipamiento.TabIndex = 37;
            lblEquipamiento.Text = "Equipamiento:";
            // 
            // cmbEquipamiento
            // 
            cmbEquipamiento.FormattingEnabled = true;
            cmbEquipamiento.Location = new Point(476, 130);
            cmbEquipamiento.Name = "cmbEquipamiento";
            cmbEquipamiento.Size = new Size(157, 23);
            cmbEquipamiento.TabIndex = 38;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(671, 55);
            lblCantidad.Margin = new Padding(4, 0, 4, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(74, 20);
            lblCantidad.TabIndex = 39;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(671, 78);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(212, 23);
            nudCantidad.TabIndex = 40;
            // 
            // lblTarifa
            // 
            lblTarifa.AutoSize = true;
            lblTarifa.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTarifa.Location = new Point(671, 107);
            lblTarifa.Margin = new Padding(4, 0, 4, 0);
            lblTarifa.Name = "lblTarifa";
            lblTarifa.Size = new Size(51, 20);
            lblTarifa.TabIndex = 41;
            lblTarifa.Text = "Tarifa:";
            // 
            // cmbTarifa
            // 
            cmbTarifa.FormattingEnabled = true;
            cmbTarifa.Location = new Point(671, 130);
            cmbTarifa.Name = "cmbTarifa";
            cmbTarifa.Size = new Size(212, 23);
            cmbTarifa.TabIndex = 42;
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(643, 165);
            btnAgregarDetalle.Margin = new Padding(4);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(129, 40);
            btnAgregarDetalle.TabIndex = 43;
            btnAgregarDetalle.Text = "Agregar detalle";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // dgvDetallesContratacion
            // 
            dgvDetallesContratacion.AllowUserToAddRows = false;
            dgvDetallesContratacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesContratacion.Location = new Point(643, 212);
            dgvDetallesContratacion.Name = "dgvDetallesContratacion";
            dgvDetallesContratacion.ReadOnly = true;
            dgvDetallesContratacion.Size = new Size(283, 163);
            dgvDetallesContratacion.TabIndex = 44;
            // 
            // btnQuitarDetalle
            // 
            btnQuitarDetalle.Location = new Point(796, 165);
            btnQuitarDetalle.Margin = new Padding(4);
            btnQuitarDetalle.Name = "btnQuitarDetalle";
            btnQuitarDetalle.Size = new Size(129, 40);
            btnQuitarDetalle.TabIndex = 45;
            btnQuitarDetalle.Text = "Quitar detalle";
            btnQuitarDetalle.UseVisualStyleBackColor = true;
            btnQuitarDetalle.Click += btnQuitarDetalle_Click;
            // 
            // btnSustituirEquipo
            // 
            btnSustituirEquipo.BackColor = Color.SteelBlue;
            btnSustituirEquipo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSustituirEquipo.ForeColor = Color.White;
            btnSustituirEquipo.Location = new Point(671, 12);
            btnSustituirEquipo.Name = "btnSustituirEquipo";
            btnSustituirEquipo.Size = new Size(128, 29);
            btnSustituirEquipo.TabIndex = 46;
            btnSustituirEquipo.Text = "Sustituir equipo";
            btnSustituirEquipo.UseVisualStyleBackColor = false;
            // 
            // FormContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(938, 387);
            Controls.Add(btnSustituirEquipo);
            Controls.Add(btnQuitarDetalle);
            Controls.Add(dgvDetallesContratacion);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(cmbTarifa);
            Controls.Add(lblTarifa);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbEquipamiento);
            Controls.Add(lblEquipamiento);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnVolver);
            Controls.Add(lblTitulo);
            Controls.Add(dgvContrataciones);
            Controls.Add(dtpFechaInicio);
            Controls.Add(dtpFechaFin);
            Controls.Add(cmbEstado);
            Controls.Add(dtpFechaContratacion);
            Controls.Add(cmbSolicitud);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(lblFechaContratacion);
            Controls.Add(lblEstado);
            Controls.Add(lblSolicitud);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormContrataciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormContrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesContratacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSolicitud;
        private Label lblEstado;
        private Label lblFechaContratacion;
        private Label lblFechaInicio;
        private Label lblFechaFin;
        private ComboBox cmbSolicitud;
        private DateTimePicker dtpFechaContratacion;
        private ComboBox cmbEstado;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private DataGridView dgvContrataciones;
        private Label lblTitulo;
        private Button btnVolver;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private Button btnCancelar;
        private Label lblEquipamiento;
        private ComboBox cmbEquipamiento;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblTarifa;
        private ComboBox cmbTarifa;
        private Button btnAgregarDetalle;
        private DataGridView dgvDetallesContratacion;
        private Button btnSustituirEquipo;
        private Button btnQuitarDetalle;
    }
}