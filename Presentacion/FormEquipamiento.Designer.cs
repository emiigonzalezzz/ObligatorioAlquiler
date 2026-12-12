namespace Presentacion
{
    partial class FormEquipamiento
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblDeposito = new Label();
            cmbDeposito = new ComboBox();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            grpTipoEquipo = new GroupBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            txtNumeroSerie = new TextBox();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            lblModelo = new Label();
            lblMarca = new Label();
            lblNumeroSerie = new Label();
            rbPorCantidad = new RadioButton();
            rbIndividualizable = new RadioButton();
            btnLimpiar = new Button();
            btnModificar = new Button();
            btnRegistrar = new Button();
            dgvEquipamiento = new DataGridView();
            grpTipoEquipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEquipamiento).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(31, 24);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(99, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(184, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(21, 62);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripcion:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(100, 60);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(184, 23);
            txtDescripcion.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(326, 24);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(126, 15);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo de equipamiento:";
            lblTipo.Click += label1_Click;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(458, 21);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(155, 23);
            cmbTipo.TabIndex = 10;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Location = new Point(359, 65);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(57, 15);
            lblDeposito.TabIndex = 11;
            lblDeposito.Text = "Deposito:";
            // 
            // cmbDeposito
            // 
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FormattingEnabled = true;
            cmbDeposito.Location = new Point(458, 62);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.Size = new Size(155, 23);
            cmbDeposito.TabIndex = 12;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(31, 103);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 13;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(99, 100);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(155, 23);
            cmbEstado.TabIndex = 14;
            // 
            // grpTipoEquipo
            // 
            grpTipoEquipo.Controls.Add(lblCantidad);
            grpTipoEquipo.Controls.Add(nudCantidad);
            grpTipoEquipo.Controls.Add(txtNumeroSerie);
            grpTipoEquipo.Controls.Add(txtMarca);
            grpTipoEquipo.Controls.Add(txtModelo);
            grpTipoEquipo.Controls.Add(lblModelo);
            grpTipoEquipo.Controls.Add(lblMarca);
            grpTipoEquipo.Controls.Add(lblNumeroSerie);
            grpTipoEquipo.Controls.Add(rbPorCantidad);
            grpTipoEquipo.Controls.Add(rbIndividualizable);
            grpTipoEquipo.Location = new Point(31, 145);
            grpTipoEquipo.Name = "grpTipoEquipo";
            grpTipoEquipo.Size = new Size(296, 180);
            grpTipoEquipo.TabIndex = 15;
            grpTipoEquipo.TabStop = false;
            grpTipoEquipo.Text = "Datos específicos del equipo";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(7, 144);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(85, 15);
            lblCantidad.TabIndex = 9;
            lblCantidad.Text = "Cantidad total:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(98, 142);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(120, 23);
            nudCantidad.TabIndex = 8;
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(110, 49);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(100, 23);
            txtNumeroSerie.TabIndex = 7;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(56, 82);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(100, 23);
            txtMarca.TabIndex = 6;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(64, 113);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(100, 23);
            txtModelo.TabIndex = 5;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(7, 116);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 4;
            lblModelo.Text = "Modelo:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(7, 85);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 3;
            lblMarca.Text = "Marca:";
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(7, 52);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(97, 15);
            lblNumeroSerie.TabIndex = 2;
            lblNumeroSerie.Text = "Numero de serie:";
            // 
            // rbPorCantidad
            // 
            rbPorCantidad.AutoSize = true;
            rbPorCantidad.Location = new Point(136, 22);
            rbPorCantidad.Name = "rbPorCantidad";
            rbPorCantidad.Size = new Size(92, 19);
            rbPorCantidad.TabIndex = 1;
            rbPorCantidad.TabStop = true;
            rbPorCantidad.Text = "Por cantidad";
            rbPorCantidad.UseVisualStyleBackColor = true;
            // 
            // rbIndividualizable
            // 
            rbIndividualizable.AutoSize = true;
            rbIndividualizable.Location = new Point(7, 22);
            rbIndividualizable.Name = "rbIndividualizable";
            rbIndividualizable.Size = new Size(107, 19);
            rbIndividualizable.TabIndex = 0;
            rbIndividualizable.TabStop = true;
            rbIndividualizable.Text = "Individualizable";
            rbIndividualizable.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(239, 356);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(129, 356);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 17;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(21, 356);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // dgvEquipamiento
            // 
            dgvEquipamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipamiento.Location = new Point(458, 156);
            dgvEquipamiento.MultiSelect = false;
            dgvEquipamiento.Name = "dgvEquipamiento";
            dgvEquipamiento.ReadOnly = true;
            dgvEquipamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipamiento.Size = new Size(240, 150);
            dgvEquipamiento.TabIndex = 19;
            // 
            // FormEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvEquipamiento);
            Controls.Add(btnRegistrar);
            Controls.Add(btnModificar);
            Controls.Add(btnLimpiar);
            Controls.Add(grpTipoEquipo);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(cmbDeposito);
            Controls.Add(lblDeposito);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Name = "FormEquipamiento";
            Text = "FormEquipamiento";
            grpTipoEquipo.ResumeLayout(false);
            grpTipoEquipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEquipamiento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblDeposito;
        private ComboBox cmbDeposito;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private GroupBox grpTipoEquipo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private TextBox txtNumeroSerie;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private Label lblModelo;
        private Label lblMarca;
        private Label lblNumeroSerie;
        private RadioButton rbPorCantidad;
        private RadioButton rbIndividualizable;
        private Button btnLimpiar;
        private Button btnModificar;
        private Button btnRegistrar;
        private DataGridView dgvEquipamiento;
    }
}