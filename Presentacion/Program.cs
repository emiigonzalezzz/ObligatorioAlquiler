namespace Presentacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            MessageBox.Show(AccesoDatos.ConexionBD.ProbarConexion());
            Application.Run(new Form1());  
        }
    }
}