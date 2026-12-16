namespace Presentacion
{
    partial class FormDevolucion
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
            lblFechaHora = new Label();
            cmbContratacion = new ComboBox();
            dtpFechaHora = new DateTimePicker();
            lblEstadoGeneral = new Label();
            cmbEstadoGeneral = new ComboBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            dgvDevoluciones = new DataGridView();
            lblTitulo = new Label();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            btnVolver = new Button();
            lblEquipamiento = new Label();
            cmbEquipamiento = new ComboBox();
            lblEstadoRecibido = new Label();
            cmbEstadoRecibido = new ComboBox();
            lblDañoDetectado = new Label();
            lblFaltante = new Label();
            txtDañoDetectado = new TextBox();
            nudFaltante = new NumericUpDown();
            lblObservacionesDetalle = new Label();
            txtObservacionesDetalle = new TextBox();
            btnQuitarDetalle = new Button();
            btnAgregarDetalle = new Button();
            dgvDetallesDevolucion = new DataGridView();
            lblCantidadRecibida = new Label();
            nudCantidadRecibida = new NumericUpDown();
            btnAgregarCargo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDevoluciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFaltante).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesDevolucion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadRecibida).BeginInit();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.Location = new Point(8, 64);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(101, 20);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratacion:";
            // 
            // lblFechaHora
            // 
            lblFechaHora.AutoSize = true;
            lblFechaHora.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaHora.Location = new Point(8, 122);
            lblFechaHora.Name = "lblFechaHora";
            lblFechaHora.Size = new Size(101, 20);
            lblFechaHora.TabIndex = 1;
            lblFechaHora.Text = "Fecha y hora:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(8, 85);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(208, 23);
            cmbContratacion.TabIndex = 2;
            // 
            // dtpFechaHora
            // 
            dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHora.Format = DateTimePickerFormat.Custom;
            dtpFechaHora.Location = new Point(8, 145);
            dtpFechaHora.Name = "dtpFechaHora";
            dtpFechaHora.Size = new Size(208, 23);
            dtpFechaHora.TabIndex = 3;
            dtpFechaHora.ValueChanged += dtpFechaHora_ValueChanged;
            // 
            // lblEstadoGeneral
            // 
            lblEstadoGeneral.AutoSize = true;
            lblEstadoGeneral.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoGeneral.Location = new Point(222, 64);
            lblEstadoGeneral.Name = "lblEstadoGeneral";
            lblEstadoGeneral.Size = new Size(115, 20);
            lblEstadoGeneral.TabIndex = 4;
            lblEstadoGeneral.Text = "Estado General:";
            // 
            // cmbEstadoGeneral
            // 
            cmbEstadoGeneral.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoGeneral.FormattingEnabled = true;
            cmbEstadoGeneral.Items.AddRange(new object[] { "En buen estado", "", "Con daños", "", "Fuera de servicio" });
            cmbEstadoGeneral.Location = new Point(222, 85);
            cmbEstadoGeneral.Name = "cmbEstadoGeneral";
            cmbEstadoGeneral.Size = new Size(208, 23);
            cmbEstadoGeneral.TabIndex = 5;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservaciones.Location = new Point(222, 122);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(113, 20);
            lblObservaciones.TabIndex = 6;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(222, 148);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(208, 53);
            txtObservaciones.TabIndex = 7;
            // 
            // dgvDevoluciones
            // 
            dgvDevoluciones.AllowUserToAddRows = false;
            dgvDevoluciones.AllowUserToDeleteRows = false;
            dgvDevoluciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevoluciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevoluciones.Location = new Point(8, 255);
            dgvDevoluciones.MultiSelect = false;
            dgvDevoluciones.Name = "dgvDevoluciones";
            dgvDevoluciones.ReadOnly = true;
            dgvDevoluciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevoluciones.Size = new Size(422, 150);
            dgvDevoluciones.TabIndex = 8;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(105, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(396, 37);
            lblTitulo.TabIndex = 9;
            lblTitulo.Text = "GESTION DE DEVOLUCIONES";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(248, 208);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(42, 208);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(789, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(110, 37);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipamiento.Location = new Point(477, 64);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(108, 20);
            lblEquipamiento.TabIndex = 25;
            lblEquipamiento.Text = "Equipamiento:";
            // 
            // cmbEquipamiento
            // 
            cmbEquipamiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipamiento.FormattingEnabled = true;
            cmbEquipamiento.Location = new Point(477, 84);
            cmbEquipamiento.Name = "cmbEquipamiento";
            cmbEquipamiento.Size = new Size(208, 23);
            cmbEquipamiento.TabIndex = 26;
            // 
            // lblEstadoRecibido
            // 
            lblEstadoRecibido.AutoSize = true;
            lblEstadoRecibido.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoRecibido.Location = new Point(477, 122);
            lblEstadoRecibido.Name = "lblEstadoRecibido";
            lblEstadoRecibido.Size = new Size(118, 20);
            lblEstadoRecibido.TabIndex = 27;
            lblEstadoRecibido.Text = "Estado recibido:";
            // 
            // cmbEstadoRecibido
            // 
            cmbEstadoRecibido.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoRecibido.FormattingEnabled = true;
            cmbEstadoRecibido.Items.AddRange(new object[] { "En buen estado", "", "Con daños", "", "Fuera de servicio" });
            cmbEstadoRecibido.Location = new Point(477, 148);
            cmbEstadoRecibido.Name = "cmbEstadoRecibido";
            cmbEstadoRecibido.Size = new Size(208, 23);
            cmbEstadoRecibido.TabIndex = 28;
            // 
            // lblDañoDetectado
            // 
            lblDañoDetectado.AutoSize = true;
            lblDañoDetectado.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDañoDetectado.Location = new Point(697, 64);
            lblDañoDetectado.Name = "lblDañoDetectado";
            lblDañoDetectado.Size = new Size(122, 20);
            lblDañoDetectado.TabIndex = 29;
            lblDañoDetectado.Text = "Daño detectado:";
            // 
            // lblFaltante
            // 
            lblFaltante.AutoSize = true;
            lblFaltante.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFaltante.Location = new Point(697, 125);
            lblFaltante.Name = "lblFaltante";
            lblFaltante.Size = new Size(132, 20);
            lblFaltante.TabIndex = 31;
            lblFaltante.Text = "Cantidad Faltante:";
            // 
            // txtDañoDetectado
            // 
            txtDañoDetectado.Location = new Point(697, 84);
            txtDañoDetectado.Name = "txtDañoDetectado";
            txtDañoDetectado.Size = new Size(202, 23);
            txtDañoDetectado.TabIndex = 32;
            // 
            // nudFaltante
            // 
            nudFaltante.Location = new Point(697, 148);
            nudFaltante.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudFaltante.Name = "nudFaltante";
            nudFaltante.Size = new Size(202, 23);
            nudFaltante.TabIndex = 33;
            // 
            // lblObservacionesDetalle
            // 
            lblObservacionesDetalle.AutoSize = true;
            lblObservacionesDetalle.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservacionesDetalle.Location = new Point(477, 181);
            lblObservacionesDetalle.Name = "lblObservacionesDetalle";
            lblObservacionesDetalle.Size = new Size(188, 20);
            lblObservacionesDetalle.TabIndex = 34;
            lblObservacionesDetalle.Text = "Observaciones del detalle:";
            // 
            // txtObservacionesDetalle
            // 
            txtObservacionesDetalle.Location = new Point(477, 204);
            txtObservacionesDetalle.Multiline = true;
            txtObservacionesDetalle.Name = "txtObservacionesDetalle";
            txtObservacionesDetalle.Size = new Size(202, 44);
            txtObservacionesDetalle.TabIndex = 35;
            // 
            // btnQuitarDetalle
            // 
            btnQuitarDetalle.Location = new Point(721, 255);
            btnQuitarDetalle.Margin = new Padding(4);
            btnQuitarDetalle.Name = "btnQuitarDetalle";
            btnQuitarDetalle.Size = new Size(129, 40);
            btnQuitarDetalle.TabIndex = 36;
            btnQuitarDetalle.Text = "Quitar detalle";
            btnQuitarDetalle.UseVisualStyleBackColor = true;
            btnQuitarDetalle.Click += btnQuitarDetalle_Click;
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(535, 255);
            btnAgregarDetalle.Margin = new Padding(4);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(129, 40);
            btnAgregarDetalle.TabIndex = 37;
            btnAgregarDetalle.Text = "Agregar equipo";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // dgvDetallesDevolucion
            // 
            dgvDetallesDevolucion.AllowUserToAddRows = false;
            dgvDetallesDevolucion.AllowUserToDeleteRows = false;
            dgvDetallesDevolucion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetallesDevolucion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesDevolucion.Location = new Point(477, 302);
            dgvDetallesDevolucion.MultiSelect = false;
            dgvDetallesDevolucion.Name = "dgvDetallesDevolucion";
            dgvDetallesDevolucion.ReadOnly = true;
            dgvDetallesDevolucion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetallesDevolucion.Size = new Size(422, 103);
            dgvDetallesDevolucion.TabIndex = 38;
            // 
            // lblCantidadRecibida
            // 
            lblCantidadRecibida.AutoSize = true;
            lblCantidadRecibida.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidadRecibida.Location = new Point(697, 181);
            lblCantidadRecibida.Name = "lblCantidadRecibida";
            lblCantidadRecibida.Size = new Size(133, 20);
            lblCantidadRecibida.TabIndex = 39;
            lblCantidadRecibida.Text = "Cantidad recibida:";
            // 
            // nudCantidadRecibida
            // 
            nudCantidadRecibida.Location = new Point(697, 204);
            nudCantidadRecibida.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidadRecibida.Name = "nudCantidadRecibida";
            nudCantidadRecibida.Size = new Size(202, 23);
            nudCantidadRecibida.TabIndex = 40;
            // 
            // btnAgregarCargo
            // 
            btnAgregarCargo.BackColor = Color.SteelBlue;
            btnAgregarCargo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregarCargo.ForeColor = Color.White;
            btnAgregarCargo.Location = new Point(573, 16);
            btnAgregarCargo.Name = "btnAgregarCargo";
            btnAgregarCargo.Size = new Size(185, 29);
            btnAgregarCargo.TabIndex = 47;
            btnAgregarCargo.Text = "Agregar cargo adicional";
            btnAgregarCargo.UseVisualStyleBackColor = false;
            btnAgregarCargo.Click += btnAgregarCargo_Click;
            // 
            // FormDevolucion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 412);
            Controls.Add(btnAgregarCargo);
            Controls.Add(nudCantidadRecibida);
            Controls.Add(lblCantidadRecibida);
            Controls.Add(dgvDetallesDevolucion);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(btnQuitarDetalle);
            Controls.Add(txtObservacionesDetalle);
            Controls.Add(lblObservacionesDetalle);
            Controls.Add(nudFaltante);
            Controls.Add(txtDañoDetectado);
            Controls.Add(lblFaltante);
            Controls.Add(lblDañoDetectado);
            Controls.Add(cmbEstadoRecibido);
            Controls.Add(lblEstadoRecibido);
            Controls.Add(cmbEquipamiento);
            Controls.Add(lblEquipamiento);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblTitulo);
            Controls.Add(dgvDevoluciones);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(cmbEstadoGeneral);
            Controls.Add(lblEstadoGeneral);
            Controls.Add(dtpFechaHora);
            Controls.Add(cmbContratacion);
            Controls.Add(lblFechaHora);
            Controls.Add(lblContratacion);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDevolucion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormDevolucion";
            Load += FormDevolucion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDevoluciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFaltante).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesDevolucion).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadRecibida).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Label lblFechaHora;
        private ComboBox cmbContratacion;
        private DateTimePicker dtpFechaHora;
        private Label lblEstadoGeneral;
        private ComboBox cmbEstadoGeneral;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private DataGridView dgvDevoluciones;
        private Label lblTitulo;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Button btnVolver;
        private Label lblEquipamiento;
        private ComboBox cmbEquipamiento;
        private Label lblEstadoRecibido;
        private ComboBox cmbEstadoRecibido;
        private Label lblDañoDetectado;
        private Label lblFaltante;
        private TextBox txtDañoDetectado;
        private NumericUpDown nudFaltante;
        private Label lblObservacionesDetalle;
        private TextBox txtObservacionesDetalle;
        private Button btnQuitarDetalle;
        private Button btnAgregarDetalle;
        private DataGridView dgvDetallesDevolucion;
        private Label lblCantidadRecibida;
        private NumericUpDown nudCantidadRecibida;
        private Button btnAgregarCargo;
    }
}