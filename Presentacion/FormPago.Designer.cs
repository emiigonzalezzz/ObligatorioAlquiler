namespace Presentacion
{
    partial class FormPago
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
            lblContratacion = new Label();
            lblFechaPago = new Label();
            cmbContratacion = new ComboBox();
            dtpFechaPago = new DateTimePicker();
            nudImporte = new NumericUpDown();
            lblImporte = new Label();
            dgvPagos = new DataGridView();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)nudImporte).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(141, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(267, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTION DE PAGOS";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.Location = new Point(12, 67);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(101, 20);
            lblContratacion.TabIndex = 1;
            lblContratacion.Text = "Contratacion:";
            // 
            // lblFechaPago
            // 
            lblFechaPago.AutoSize = true;
            lblFechaPago.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaPago.Location = new Point(12, 127);
            lblFechaPago.Name = "lblFechaPago";
            lblFechaPago.Size = new Size(113, 20);
            lblFechaPago.TabIndex = 2;
            lblFechaPago.Text = "Fecha de pago:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(12, 90);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(215, 23);
            cmbContratacion.TabIndex = 3;
            // 
            // dtpFechaPago
            // 
            dtpFechaPago.Location = new Point(12, 150);
            dtpFechaPago.Name = "dtpFechaPago";
            dtpFechaPago.Size = new Size(215, 23);
            dtpFechaPago.TabIndex = 4;
            // 
            // nudImporte
            // 
            nudImporte.Location = new Point(247, 90);
            nudImporte.Name = "nudImporte";
            nudImporte.Size = new Size(206, 23);
            nudImporte.TabIndex = 5;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.Location = new Point(247, 68);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(67, 20);
            lblImporte.TabIndex = 6;
            lblImporte.Text = "Importe:";
            // 
            // dgvPagos
            // 
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(28, 227);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.Size = new Size(473, 110);
            dgvPagos.TabIndex = 7;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(372, 180);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(13, 180);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(437, 9);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(101, 32);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // FormPago
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 347);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(dgvPagos);
            Controls.Add(lblImporte);
            Controls.Add(nudImporte);
            Controls.Add(dtpFechaPago);
            Controls.Add(cmbContratacion);
            Controls.Add(lblFechaPago);
            Controls.Add(lblContratacion);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPago";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormPago";
            ((System.ComponentModel.ISupportInitialize)nudImporte).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblContratacion;
        private Label lblFechaPago;
        private ComboBox cmbContratacion;
        private DateTimePicker dtpFechaPago;
        private NumericUpDown nudImporte;
        private Label lblImporte;
        private DataGridView dgvPagos;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private Button btnVolver;
    }
}