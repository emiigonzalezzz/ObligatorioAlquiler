namespace Presentacion
{
    partial class FormEntrega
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
            lblModalidad = new Label();
            lblLugar = new Label();
            cmbContratacion = new ComboBox();
            cmbModalidad = new ComboBox();
            dtpFechaHora = new DateTimePicker();
            dgvEntregas = new DataGridView();
            lblTitulo = new Label();
            btnVolver = new Button();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            cmbDeposito = new ComboBox();
            lblDeposito = new Label();
            txtLugar = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvEntregas).BeginInit();
            SuspendLayout();
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContratacion.Location = new Point(28, 63);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(101, 20);
            lblContratacion.TabIndex = 0;
            lblContratacion.Text = "Contratacion:";
            // 
            // lblFechaHora
            // 
            lblFechaHora.AutoSize = true;
            lblFechaHora.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaHora.Location = new Point(28, 123);
            lblFechaHora.Name = "lblFechaHora";
            lblFechaHora.Size = new Size(101, 20);
            lblFechaHora.TabIndex = 1;
            lblFechaHora.Text = "Fecha y hora:";
            // 
            // lblModalidad
            // 
            lblModalidad.AutoSize = true;
            lblModalidad.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModalidad.Location = new Point(264, 63);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Size = new Size(87, 20);
            lblModalidad.TabIndex = 2;
            lblModalidad.Text = "Modalidad:";
            // 
            // lblLugar
            // 
            lblLugar.AutoSize = true;
            lblLugar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLugar.Location = new Point(264, 123);
            lblLugar.Name = "lblLugar";
            lblLugar.Size = new Size(53, 20);
            lblLugar.TabIndex = 3;
            lblLugar.Text = "Lugar:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(28, 86);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(210, 23);
            cmbContratacion.TabIndex = 4;
            // 
            // cmbModalidad
            // 
            cmbModalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModalidad.FormattingEnabled = true;
            cmbModalidad.Location = new Point(264, 86);
            cmbModalidad.Name = "cmbModalidad";
            cmbModalidad.Size = new Size(196, 23);
            cmbModalidad.TabIndex = 5;
            // 
            // dtpFechaHora
            // 
            dtpFechaHora.Location = new Point(28, 146);
            dtpFechaHora.Name = "dtpFechaHora";
            dtpFechaHora.Size = new Size(210, 23);
            dtpFechaHora.TabIndex = 6;
            // 
            // dgvEntregas
            // 
            dgvEntregas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntregas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEntregas.Location = new Point(12, 223);
            dgvEntregas.Name = "dgvEntregas";
            dgvEntregas.Size = new Size(448, 155);
            dgvEntregas.TabIndex = 8;
            dgvEntregas.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(67, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(300, 37);
            lblTitulo.TabIndex = 9;
            lblTitulo.Text = "GESTION DE ENTREGA";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(373, 17);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(87, 29);
            btnVolver.TabIndex = 24;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(293, 176);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 40);
            btnLimpiar.TabIndex = 25;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(67, 176);
            btnRegistrar.Margin = new Padding(4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 40);
            btnRegistrar.TabIndex = 26;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // cmbDeposito
            // 
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FormattingEnabled = true;
            cmbDeposito.Location = new Point(264, 146);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.Size = new Size(196, 23);
            cmbDeposito.TabIndex = 28;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeposito.Location = new Point(264, 123);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(74, 20);
            lblDeposito.TabIndex = 29;
            lblDeposito.Text = "Deposito:";
            // 
            // txtLugar
            // 
            txtLugar.Location = new Point(264, 146);
            txtLugar.Name = "txtLugar";
            txtLugar.Size = new Size(196, 23);
            txtLugar.TabIndex = 30;
            // 
            // FormEntrega
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 381);
            Controls.Add(txtLugar);
            Controls.Add(lblDeposito);
            Controls.Add(cmbDeposito);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnVolver);
            Controls.Add(lblTitulo);
            Controls.Add(dgvEntregas);
            Controls.Add(dtpFechaHora);
            Controls.Add(cmbModalidad);
            Controls.Add(cmbContratacion);
            Controls.Add(lblLugar);
            Controls.Add(lblModalidad);
            Controls.Add(lblFechaHora);
            Controls.Add(lblContratacion);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEntrega";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormEntrega";
            ((System.ComponentModel.ISupportInitialize)dgvEntregas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContratacion;
        private Label lblFechaHora;
        private Label lblModalidad;
        private Label lblLugar;
        private ComboBox cmbContratacion;
        private ComboBox cmbModalidad;
        private DateTimePicker dtpFechaHora;
        private DataGridView dgvEntregas;
        private Label lblTitulo;
        private Button btnVolver;
        private Button btnLimpiar;
        private Button btnRegistrar;
        private ComboBox cmbDeposito;
        private Label lblDeposito;
        private TextBox txtLugar;
    }
}