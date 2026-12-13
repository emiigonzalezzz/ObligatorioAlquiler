namespace Presentacion
{
    partial class FormSustituirEquipo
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
            btnVolver = new Button();
            lblTitulo = new Label();
            cmbContratacion = new ComboBox();
            lblReserva = new Label();
            cmbReserva = new ComboBox();
            lblUnidadSustituta = new Label();
            cmbUnidadSustituta = new ComboBox();
            btnSustituir = new Button();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.Location = new Point(27, 58);
            lblContratacion.Margin = new Padding(4, 0, 4, 0);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(101, 20);
            lblContratacion.TabIndex = 21;
            lblContratacion.Text = "Contratacion:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(162, 246);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(89, 29);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(13, 9);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(262, 37);
            lblTitulo.TabIndex = 25;
            lblTitulo.Text = "SUSTITUIR EQUIPO";
            // 
            // cmbContratacion
            // 
            cmbContratacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(28, 82);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(224, 23);
            cmbContratacion.TabIndex = 26;
            // 
            // lblReserva
            // 
            lblReserva.AutoSize = true;
            lblReserva.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReserva.Location = new Point(27, 116);
            lblReserva.Margin = new Padding(4, 0, 4, 0);
            lblReserva.Name = "lblReserva";
            lblReserva.Size = new Size(67, 20);
            lblReserva.TabIndex = 27;
            lblReserva.Text = "Reserva:";
            // 
            // cmbReserva
            // 
            cmbReserva.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReserva.FormattingEnabled = true;
            cmbReserva.Location = new Point(28, 140);
            cmbReserva.Name = "cmbReserva";
            cmbReserva.Size = new Size(224, 23);
            cmbReserva.TabIndex = 28;
            // 
            // lblUnidadSustituta
            // 
            lblUnidadSustituta.AutoSize = true;
            lblUnidadSustituta.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnidadSustituta.Location = new Point(27, 174);
            lblUnidadSustituta.Margin = new Padding(4, 0, 4, 0);
            lblUnidadSustituta.Name = "lblUnidadSustituta";
            lblUnidadSustituta.Size = new Size(110, 20);
            lblUnidadSustituta.TabIndex = 29;
            lblUnidadSustituta.Text = "Nueva unidad:";
            // 
            // cmbUnidadSustituta
            // 
            cmbUnidadSustituta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnidadSustituta.FormattingEnabled = true;
            cmbUnidadSustituta.Location = new Point(28, 198);
            cmbUnidadSustituta.Name = "cmbUnidadSustituta";
            cmbUnidadSustituta.Size = new Size(224, 23);
            cmbUnidadSustituta.TabIndex = 30;
            // 
            // btnSustituir
            // 
            btnSustituir.Location = new Point(26, 241);
            btnSustituir.Margin = new Padding(4);
            btnSustituir.Name = "btnSustituir";
            btnSustituir.Size = new Size(129, 40);
            btnSustituir.TabIndex = 31;
            btnSustituir.Text = "Confirmar sustitucion";
            btnSustituir.UseVisualStyleBackColor = true;
            // 
            // FormSustituirEquipo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(285, 294);
            Controls.Add(btnSustituir);
            Controls.Add(cmbUnidadSustituta);
            Controls.Add(lblUnidadSustituta);
            Controls.Add(cmbReserva);
            Controls.Add(lblReserva);
            Controls.Add(cmbContratacion);
            Controls.Add(lblTitulo);
            Controls.Add(btnVolver);
            Controls.Add(lblContratacion);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSustituirEquipo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormSustituirEquipo";
            Load += FormSustituirEquipo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Button btnVolver;
        private Label lblTitulo;
        private ComboBox cmbContratacion;
        private Label lblReserva;
        private ComboBox cmbReserva;
        private Label lblUnidadSustituta;
        private ComboBox cmbUnidadSustituta;
        private Button btnSustituir;
    }
}