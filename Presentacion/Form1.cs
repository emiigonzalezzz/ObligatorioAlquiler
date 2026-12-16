namespace Presentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnPreparaciones.Click += btnPreparaciones_Click;
            btnEntregas.Click += btnEntregas_Click;
            btnDevoluciones.Click += btnDevoluciones_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes formulario = new FormClientes();
            formulario.ShowDialog();
        }

        private void btnDepositos_Click(object sender, EventArgs e)
        {
            FormDepositos formulario = new FormDepositos();
            formulario.ShowDialog();
        }

        private void btnTipos_Click(object sender, EventArgs e)
        {
            FormTiposEquipamiento formulario = new FormTiposEquipamiento();
            formulario.ShowDialog();
        }

        private void btnEquipamiento_Click(object sender, EventArgs e)
        {
            FormEquipamiento formulario = new FormEquipamiento();
            formulario.ShowDialog();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            FormInventario formulario = new FormInventario();
            formulario.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnSolicitudes_Click(object sender, EventArgs e)
        {
            FormSolicitudes formulario = new FormSolicitudes();
            formulario.ShowDialog();
        }

        private void btnContrataciones_Click(object sender, EventArgs e)
        {
            FormContrataciones formulario = new FormContrataciones();
            formulario.ShowDialog();
        }

        private void btnDetalleSolicitud_Click(object sender, EventArgs e)
        {
            FormDetalleSolicitud formulario = new FormDetalleSolicitud();
            formulario.ShowDialog();
        }
        private void btnPreparaciones_Click(object sender, EventArgs e)
        {
            FormPreparacion formulario = new FormPreparacion();
            formulario.ShowDialog();
        }
        private void btnEntregas_Click(object sender, EventArgs e)
        {
            FormEntrega formulario = new FormEntrega();
            formulario.ShowDialog();
        }
        private void btnDevoluciones_Click(object sender, EventArgs e)
        {
            FormDevolucion formulario = new FormDevolucion();
            formulario.ShowDialog();
        }

        private void btnMantenimiento_Click(object sender, EventArgs e)
        {
            FormMantenimiento formulario = new FormMantenimiento();
            formulario.ShowDialog();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            FormPago formulario = new FormPago();
            formulario.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FormReportes formulario = new FormReportes();
            formulario.ShowDialog();
        }
    }
}
