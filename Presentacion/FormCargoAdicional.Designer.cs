namespace Presentacion
{
    partial class FormCargoAdicional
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
            lblConcepto = new Label();
            txtConcepto = new TextBox();
            lblImporte = new Label();
            nudImporte = new NumericUpDown();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            btnAceptar = new Button();
            btnVolver = new Button();
            btnCancelar = new Button();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)nudImporte).BeginInit();
            SuspendLayout();
            // 
            // lblConcepto
            // 
            lblConcepto.AutoSize = true;
            lblConcepto.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConcepto.Location = new Point(12, 65);
            lblConcepto.Name = "lblConcepto";
            lblConcepto.Size = new Size(78, 20);
            lblConcepto.TabIndex = 0;
            lblConcepto.Text = "Concepto:";
            // 
            // txtConcepto
            // 
            txtConcepto.Location = new Point(12, 88);
            txtConcepto.Name = "txtConcepto";
            txtConcepto.Size = new Size(155, 23);
            txtConcepto.TabIndex = 1;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.Location = new Point(12, 126);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(67, 20);
            lblImporte.TabIndex = 2;
            lblImporte.Text = "Importe:";
            // 
            // nudImporte
            // 
            nudImporte.DecimalPlaces = 2;
            nudImporte.Location = new Point(12, 149);
            nudImporte.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudImporte.Name = "nudImporte";
            nudImporte.Size = new Size(155, 23);
            nudImporte.TabIndex = 3;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservaciones.Location = new Point(184, 65);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(113, 20);
            lblObservaciones.TabIndex = 4;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(185, 89);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(155, 57);
            txtObservaciones.TabIndex = 5;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(29, 179);
            btnAceptar.Margin = new Padding(4);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(129, 40);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(278, 12);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(62, 32);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(185, 179);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(129, 40);
            btnCancelar.TabIndex = 25;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(63, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(193, 32);
            lblTitulo.TabIndex = 26;
            lblTitulo.Text = "Cargo adicional";
            // 
            // FormCargoAdicional
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(348, 229);
            Controls.Add(lblTitulo);
            Controls.Add(btnCancelar);
            Controls.Add(btnVolver);
            Controls.Add(btnAceptar);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(nudImporte);
            Controls.Add(lblImporte);
            Controls.Add(txtConcepto);
            Controls.Add(lblConcepto);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCargoAdicional";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormCargoAdicional";
            ((System.ComponentModel.ISupportInitialize)nudImporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblConcepto;
        private TextBox txtConcepto;
        private Label lblImporte;
        private NumericUpDown nudImporte;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Button btnAceptar;
        private Button btnVolver;
        private Button btnCancelar;
        private Label lblTitulo;
    }
}