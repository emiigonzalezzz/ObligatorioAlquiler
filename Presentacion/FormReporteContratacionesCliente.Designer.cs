namespace Presentacion
{
    partial class FormReporteContratacionesCliente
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
            btnVolver = new Button();
            lblFechaFin = new Label();
            lblFechaInicio = new Label();
            btnConsultar = new Button();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            dgvReporte = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(76, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(301, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Contrataciones por cliente";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(356, 312);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(87, 29);
            btnVolver.TabIndex = 37;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaFin.Location = new Point(243, 56);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(93, 20);
            lblFechaFin.TabIndex = 36;
            lblFechaFin.Text = "Fecha hasta:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaInicio.Location = new Point(12, 56);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(97, 20);
            lblFechaInicio.TabIndex = 35;
            lblFechaInicio.Text = "Fecha desde:";
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(161, 109);
            btnConsultar.Margin = new Padding(4);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(129, 40);
            btnConsultar.TabIndex = 34;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(243, 79);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 33;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(12, 79);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 32;
            // 
            // dgvReporte
            // 
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(12, 156);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.Size = new Size(431, 150);
            dgvReporte.TabIndex = 31;
            // 
            // FormReporteContratacionesCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 347);
            Controls.Add(btnVolver);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(btnConsultar);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(dgvReporte);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReporteContratacionesCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormReporteContratacionesCliente";
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnVolver;
        private Label lblFechaFin;
        private Label lblFechaInicio;
        private Button btnConsultar;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private DataGridView dgvReporte;
    }
}