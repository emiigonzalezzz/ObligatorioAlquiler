using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class ConexionBD
    {
        private static string cadenaConexion =
            @"Data Source=localhost\SQLEXPRESS;
              Initial Catalog=AlquilerEquipamiento;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()

        {
            return new SqlConnection(cadenaConexion);
        }

        public static string ProbarConexion()
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    return "¡Conexión exitosa con la base de datos!";
                }
            }
            catch (Exception ex)
            {
                return "Error de conexión: " + ex.Message;
            }
        }

    }
}
