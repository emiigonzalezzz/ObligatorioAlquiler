namespace Presentacion
{
    partial class FormReporteIncidenciasDevoluciones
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
            btnVolver = new Button();
            dgvReporte = new DataGridView();
            btnConsultar = new Button();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(357, 263);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(87, 29);
            btnVolver.TabIndex = 35;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // dgvReporte
            // 
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(13, 107);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.Size = new Size(431, 150);
            dgvReporte.TabIndex = 34;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(160, 60);
            btnConsultar.Margin = new Padding(4);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(129, 40);
            btnConsultar.TabIndex = 33;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(69, 9);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(315, 32);
            lblTitulo.TabIndex = 32;
            lblTitulo.Text = "Incidencias en devoluciones";
            // 
            // FormReporteIncidenciasDevoluciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 301);
            Controls.Add(btnVolver);
            Controls.Add(dgvReporte);
            Controls.Add(btnConsultar);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReporteIncidenciasDevoluciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormReporteIncidenciasDevoluciones";
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVolver;
        private DataGridView dgvReporte;
        private Button btnConsultar;
        private Label lblTitulo;
    }
}