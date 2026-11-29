namespace Presentacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            MessageBox.Show(AccesoDatos.ConexionBD.ProbarConexion());
            Application.Run(new FormEquipamiento());  
        }
    }
}