using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class PreparacionRepositorio : IPreparacionRepositorio
    {
        public List<Preparacion> ObtenerTodos()
        {
            List<Preparacion> preparaciones = new List<Preparacion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    SELECT idPreparacion, fecha, estado, observaciones, idContratacion
                    FROM PREPARACION";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    Preparacion preparacion = new Preparacion();
                    preparacion.IdPreparacion = Convert.ToInt32(lector["idPreparacion"]);
                    preparacion.Fecha = Convert.ToDateTime(lector["fecha"]);
                    preparacion.Estado = lector["estado"].ToString();
                    preparacion.Observaciones = lector["observaciones"].ToString();
                    preparacion.IdContratacion = Convert.ToInt32(lector["idContratacion"]);
                    preparaciones.Add(preparacion);
                }
            }
            return preparaciones;
        }
        public void Agregar(Preparacion preparacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    INSERT INTO PREPARACION(fecha, estado, observaciones, idContratacion)
                    VALUES(@fecha, @estado, @observaciones, @idContratacion)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@fecha", preparacion.Fecha);
                comando.Parameters.AddWithValue("@estado", preparacion.Estado);
                comando.Parameters.AddWithValue("@observaciones", (object)preparacion.Observaciones ?? DBNull.Value);
                comando.Parameters.AddWithValue("@idContratacion", preparacion.IdContratacion);
                comando.ExecuteNonQuery();
            }
        }
    }
}
