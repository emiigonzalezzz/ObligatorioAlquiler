namespace Presentacion
{
    partial class FormReportes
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
            btnEquipamientoMasAlquilado = new Button();
            btnCuentasPorCobrar = new Button();
            btnIncidencias = new Button();
            btnContratacionesCliente = new Button();
            btnDisponibilidad = new Button();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(136, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(148, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REPORTES";
            // 
            // btnEquipamientoMasAlquilado
            // 
            btnEquipamientoMasAlquilado.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEquipamientoMasAlquilado.Location = new Point(216, 83);
            btnEquipamientoMasAlquilado.Name = "btnEquipamientoMasAlquilado";
            btnEquipamientoMasAlquilado.Size = new Size(198, 59);
            btnEquipamientoMasAlquilado.TabIndex = 1;
            btnEquipamientoMasAlquilado.Text = "Equipamiento más alquilado";
            btnEquipamientoMasAlquilado.UseVisualStyleBackColor = true;
            btnEquipamientoMasAlquilado.Click += btnEquipamientoMasAlquilado_Click;
            // 
            // btnCuentasPorCobrar
            // 
            btnCuentasPorCobrar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCuentasPorCobrar.Location = new Point(216, 148);
            btnCuentasPorCobrar.Name = "btnCuentasPorCobrar";
            btnCuentasPorCobrar.Size = new Size(198, 59);
            btnCuentasPorCobrar.TabIndex = 2;
            btnCuentasPorCobrar.Text = "Estado de cuentas por cobrar";
            btnCuentasPorCobrar.UseVisualStyleBackColor = true;
            btnCuentasPorCobrar.Click += btnCuentasPorCobrar_Click;
            // 
            // btnIncidencias
            // 
            btnIncidencias.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIncidencias.Location = new Point(106, 213);
            btnIncidencias.Name = "btnIncidencias";
            btnIncidencias.Size = new Size(198, 59);
            btnIncidencias.TabIndex = 3;
            btnIncidencias.Text = "Incidencias en devoluciones";
            btnIncidencias.UseVisualStyleBackColor = true;
            btnIncidencias.Click += btnIncidencias_Click;
            // 
            // btnContratacionesCliente
            // 
            btnContratacionesCliente.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContratacionesCliente.Location = new Point(12, 82);
            btnContratacionesCliente.Name = "btnContratacionesCliente";
            btnContratacionesCliente.Size = new Size(198, 59);
            btnContratacionesCliente.TabIndex = 4;
            btnContratacionesCliente.Text = "Contrataciones por cliente";
            btnContratacionesCliente.UseVisualStyleBackColor = true;
            btnContratacionesCliente.Click += btnContratacionesCliente_Click;
            // 
            // btnDisponibilidad
            // 
            btnDisponibilidad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDisponibilidad.Location = new Point(12, 147);
            btnDisponibilidad.Name = "btnDisponibilidad";
            btnDisponibilidad.Size = new Size(198, 59);
            btnDisponibilidad.TabIndex = 5;
            btnDisponibilidad.Text = "Disponibilidad de equipamiento";
            btnDisponibilidad.UseVisualStyleBackColor = true;
            btnDisponibilidad.Click += btnDisponibilidad_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(337, 9);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(83, 30);
            btnVolver.TabIndex = 25;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 290);
            Controls.Add(btnVolver);
            Controls.Add(btnDisponibilidad);
            Controls.Add(btnContratacionesCliente);
            Controls.Add(btnIncidencias);
            Controls.Add(btnCuentasPorCobrar);
            Controls.Add(btnEquipamientoMasAlquilado);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormReportes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnEquipamientoMasAlquilado;
        private Button btnCuentasPorCobrar;
        private Button btnIncidencias;
        private Button btnContratacionesCliente;
        private Button btnDisponibilidad;
        private Button btnVolver;
    }
}