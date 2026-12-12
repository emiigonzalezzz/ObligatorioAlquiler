namespace Presentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
    }
}
