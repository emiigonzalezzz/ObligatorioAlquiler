namespace Presentacion
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnClientes = new Button();
            btnSalir = new Button();
            btnSolicitudes = new Button();
            btnInventario = new Button();
            btnTipos = new Button();
            btnDepositos = new Button();
            btnDevoluciones = new Button();
            btnContrataciones = new Button();
            btnReportes = new Button();
            btnEquipamiento = new Button();
            btnDetalleSolicitud = new Button();
            btnPreparaciones = new Button();
            btnEntregas = new Button();
            btnMantenimiento = new Button();
            btnPagos = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(146, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(500, 55);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SISTEMA DE GESTION DE ALQUILERES";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.Location = new Point(242, 64);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(307, 23);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administracion de equipamiento audiovisual";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitulo.Click += label1_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.SteelBlue;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClientes.ForeColor = Color.White;
            btnClientes.Location = new Point(27, 100);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(235, 33);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.IndianRed;
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(229, 359);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(320, 40);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnSolicitudes
            // 
            btnSolicitudes.BackColor = Color.SteelBlue;
            btnSolicitudes.FlatStyle = FlatStyle.Flat;
            btnSolicitudes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSolicitudes.ForeColor = Color.White;
            btnSolicitudes.Location = new Point(537, 102);
            btnSolicitudes.Name = "btnSolicitudes";
            btnSolicitudes.Size = new Size(235, 33);
            btnSolicitudes.TabIndex = 11;
            btnSolicitudes.Text = "Solicitudes";
            btnSolicitudes.UseVisualStyleBackColor = false;
            btnSolicitudes.Click += btnSolicitudes_Click;
            // 
            // btnInventario
            // 
            btnInventario.BackColor = Color.SteelBlue;
            btnInventario.FlatStyle = FlatStyle.Flat;
            btnInventario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInventario.ForeColor = Color.White;
            btnInventario.Location = new Point(288, 102);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(235, 31);
            btnInventario.TabIndex = 12;
            btnInventario.Text = "Inventario";
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnTipos
            // 
            btnTipos.BackColor = Color.SteelBlue;
            btnTipos.FlatStyle = FlatStyle.Flat;
            btnTipos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTipos.ForeColor = Color.White;
            btnTipos.Location = new Point(27, 149);
            btnTipos.Name = "btnTipos";
            btnTipos.Size = new Size(235, 33);
            btnTipos.TabIndex = 13;
            btnTipos.Text = "Tipos de equipamiento";
            btnTipos.UseVisualStyleBackColor = false;
            btnTipos.Click += btnTipos_Click;
            // 
            // btnDepositos
            // 
            btnDepositos.BackColor = Color.SteelBlue;
            btnDepositos.FlatStyle = FlatStyle.Flat;
            btnDepositos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDepositos.ForeColor = Color.White;
            btnDepositos.Location = new Point(288, 151);
            btnDepositos.Name = "btnDepositos";
            btnDepositos.Size = new Size(235, 31);
            btnDepositos.TabIndex = 14;
            btnDepositos.Text = "Depositos";
            btnDepositos.UseVisualStyleBackColor = false;
            btnDepositos.Click += btnDepositos_Click;
            // 
            // btnDevoluciones
            // 
            btnDevoluciones.BackColor = Color.SteelBlue;
            btnDevoluciones.FlatStyle = FlatStyle.Flat;
            btnDevoluciones.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDevoluciones.ForeColor = Color.White;
            btnDevoluciones.Location = new Point(27, 198);
            btnDevoluciones.Name = "btnDevoluciones";
            btnDevoluciones.Size = new Size(235, 33);
            btnDevoluciones.TabIndex = 15;
            btnDevoluciones.Text = "Devoluciones";
            btnDevoluciones.UseVisualStyleBackColor = false;
            // 
            // btnContrataciones
            // 
            btnContrataciones.BackColor = Color.SteelBlue;
            btnContrataciones.FlatStyle = FlatStyle.Flat;
            btnContrataciones.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContrataciones.ForeColor = Color.White;
            btnContrataciones.Location = new Point(537, 151);
            btnContrataciones.Name = "btnContrataciones";
            btnContrataciones.Size = new Size(235, 33);
            btnContrataciones.TabIndex = 16;
            btnContrataciones.Text = "Contrataciones";
            btnContrataciones.UseVisualStyleBackColor = false;
            btnContrataciones.Click += btnContrataciones_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.SteelBlue;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(537, 198);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(235, 33);
            btnReportes.TabIndex = 17;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnEquipamiento
            // 
            btnEquipamiento.BackColor = Color.SteelBlue;
            btnEquipamiento.FlatStyle = FlatStyle.Flat;
            btnEquipamiento.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEquipamiento.ForeColor = Color.White;
            btnEquipamiento.Location = new Point(288, 198);
            btnEquipamiento.Name = "btnEquipamiento";
            btnEquipamiento.Size = new Size(235, 33);
            btnEquipamiento.TabIndex = 18;
            btnEquipamiento.Text = "Equipamiento";
            btnEquipamiento.UseVisualStyleBackColor = false;
            btnEquipamiento.Click += btnEquipamiento_Click;
            // 
            // btnDetalleSolicitud
            // 
            btnDetalleSolicitud.BackColor = Color.SteelBlue;
            btnDetalleSolicitud.FlatStyle = FlatStyle.Flat;
            btnDetalleSolicitud.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDetalleSolicitud.ForeColor = Color.White;
            btnDetalleSolicitud.Location = new Point(27, 246);
            btnDetalleSolicitud.Name = "btnDetalleSolicitud";
            btnDetalleSolicitud.Size = new Size(235, 33);
            btnDetalleSolicitud.TabIndex = 19;
            btnDetalleSolicitud.Text = "Detalle de solicitud";
            btnDetalleSolicitud.UseVisualStyleBackColor = false;
            btnDetalleSolicitud.Click += btnDetalleSolicitud_Click;
            // 
            // btnPreparaciones
            // 
            btnPreparaciones.BackColor = Color.SteelBlue;
            btnPreparaciones.FlatStyle = FlatStyle.Flat;
            btnPreparaciones.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPreparaciones.ForeColor = Color.White;
            btnPreparaciones.Location = new Point(288, 246);
            btnPreparaciones.Name = "btnPreparaciones";
            btnPreparaciones.Size = new Size(235, 33);
            btnPreparaciones.TabIndex = 20;
            btnPreparaciones.Text = "Preparaciones";
            btnPreparaciones.UseVisualStyleBackColor = false;
            // 
            // btnEntregas
            // 
            btnEntregas.BackColor = Color.SteelBlue;
            btnEntregas.FlatStyle = FlatStyle.Flat;
            btnEntregas.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntregas.ForeColor = Color.White;
            btnEntregas.Location = new Point(537, 246);
            btnEntregas.Name = "btnEntregas";
            btnEntregas.Size = new Size(235, 33);
            btnEntregas.TabIndex = 21;
            btnEntregas.Text = "Entregas";
            btnEntregas.UseVisualStyleBackColor = false;
            // 
            // btnMantenimiento
            // 
            btnMantenimiento.BackColor = Color.SteelBlue;
            btnMantenimiento.FlatStyle = FlatStyle.Flat;
            btnMantenimiento.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMantenimiento.ForeColor = Color.White;
            btnMantenimiento.Location = new Point(27, 297);
            btnMantenimiento.Name = "btnMantenimiento";
            btnMantenimiento.Size = new Size(235, 33);
            btnMantenimiento.TabIndex = 22;
            btnMantenimiento.Text = "Mantenimiento";
            btnMantenimiento.UseVisualStyleBackColor = false;
            btnMantenimiento.Click += btnMantenimiento_Click;
            // 
            // btnPagos
            // 
            btnPagos.BackColor = Color.SteelBlue;
            btnPagos.FlatStyle = FlatStyle.Flat;
            btnPagos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPagos.ForeColor = Color.White;
            btnPagos.Location = new Point(288, 297);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(235, 33);
            btnPagos.TabIndex = 23;
            btnPagos.Text = "Pagos";
            btnPagos.UseVisualStyleBackColor = false;
            btnPagos.Click += btnPagos_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 411);
            Controls.Add(btnPagos);
            Controls.Add(btnMantenimiento);
            Controls.Add(btnEntregas);
            Controls.Add(btnPreparaciones);
            Controls.Add(btnDetalleSolicitud);
            Controls.Add(btnEquipamiento);
            Controls.Add(btnReportes);
            Controls.Add(btnContrataciones);
            Controls.Add(btnDevoluciones);
            Controls.Add(btnDepositos);
            Controls.Add(btnTipos);
            Controls.Add(btnInventario);
            Controls.Add(btnSolicitudes);
            Controls.Add(btnSalir);
            Controls.Add(btnClientes);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestion de Alquileres";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnClientes;
        private Button btnSalir;
        private Button btnSolicitudes;
        private Button btnInventario;
        private Button btnTipos;
        private Button btnDepositos;
        private Button btnDevoluciones;
        private Button btnContrataciones;
        private Button btnReportes;
        private Button btnEquipamiento;
        private Button btnDetalleSolicitud;
        private Button btnPreparaciones;
        private Button btnEntregas;
        private Button btnMantenimiento;
        private Button btnPagos;
    }
}
