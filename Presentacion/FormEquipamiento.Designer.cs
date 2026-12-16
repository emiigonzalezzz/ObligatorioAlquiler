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
            btnVolver = new Button();
            lblTitulo = new Label();
            grpTipoEquipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEquipamiento).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(10, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(61, 17);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(219, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(10, 111);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(80, 17);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripcion:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(10, 131);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(219, 23);
            txtDescripcion.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipo.Location = new Point(276, 111);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(144, 17);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo de equipamiento:";
            lblTipo.Click += label1_Click;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(276, 131);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(219, 23);
            cmbTipo.TabIndex = 10;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeposito.Location = new Point(276, 56);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(65, 17);
            lblDeposito.TabIndex = 11;
            lblDeposito.Text = "Deposito:";
            // 
            // cmbDeposito
            // 
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FormattingEnabled = true;
            cmbDeposito.Location = new Point(276, 76);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.Size = new Size(219, 23);
            cmbDeposito.TabIndex = 12;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(10, 161);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(52, 17);
            lblEstado.TabIndex = 13;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(10, 179);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(219, 23);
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
            grpTipoEquipo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTipoEquipo.Location = new Point(542, 56);
            grpTipoEquipo.Name = "grpTipoEquipo";
            grpTipoEquipo.Size = new Size(296, 176);
            grpTipoEquipo.TabIndex = 15;
            grpTipoEquipo.TabStop = false;
            grpTipoEquipo.Text = "Datos específicos del equipo";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(7, 146);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(97, 17);
            lblCantidad.TabIndex = 9;
            lblCantidad.Text = "Cantidad total:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(105, 144);
            nudCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(176, 25);
            nudCantidad.TabIndex = 8;
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(123, 49);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(158, 25);
            txtNumeroSerie.TabIndex = 7;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(61, 82);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(220, 25);
            txtMarca.TabIndex = 6;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(61, 113);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(217, 25);
            txtModelo.TabIndex = 5;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(7, 116);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(57, 17);
            lblModelo.TabIndex = 4;
            lblModelo.Text = "Modelo:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(7, 85);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(48, 17);
            lblMarca.TabIndex = 3;
            lblMarca.Text = "Marca:";
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(7, 52);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(112, 17);
            lblNumeroSerie.TabIndex = 2;
            lblNumeroSerie.Text = "Numero de serie:";
            // 
            // rbPorCantidad
            // 
            rbPorCantidad.AutoSize = true;
            rbPorCantidad.Location = new Point(136, 22);
            rbPorCantidad.Name = "rbPorCantidad";
            rbPorCantidad.Size = new Size(103, 21);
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
            rbIndividualizable.Size = new Size(119, 21);
            rbIndividualizable.TabIndex = 0;
            rbIndividualizable.TabStop = true;
            rbIndividualizable.Text = "Individualizable";
            rbIndividualizable.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(645, 252);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(136, 33);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.Location = new Point(359, 252);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(136, 33);
            btnModificar.TabIndex = 17;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(51, 252);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(136, 33);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // dgvEquipamiento
            // 
            dgvEquipamiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipamiento.Location = new Point(51, 291);
            dgvEquipamiento.MultiSelect = false;
            dgvEquipamiento.Name = "dgvEquipamiento";
            dgvEquipamiento.ReadOnly = true;
            dgvEquipamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipamiento.Size = new Size(730, 133);
            dgvEquipamiento.TabIndex = 19;
            dgvEquipamiento.CellClick += dgvEquipamiento_CellClick;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.IndianRed;
            btnVolver.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(714, 9);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(117, 29);
            btnVolver.TabIndex = 20;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(241, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(381, 37);
            lblTitulo.TabIndex = 21;
            lblTitulo.Text = "GESTION DE EQUIPAMIENTO";
            // 
            // FormEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(843, 450);
            Controls.Add(lblTitulo);
            Controls.Add(btnVolver);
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
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEquipamiento";
            StartPosition = FormStartPosition.CenterScreen;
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
        private Button btnVolver;
        private Label lblTitulo;
    }
}