using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class SolicitudRepositorio : ISolicitudRepositorio
    {
        public List<Solicitud> ObtenerTodos()
        {
            List<Solicitud> solicitudes = new List<Solicitud>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"SELECT idSolicitud, fechaSolicitud,estadoSolicitud, observaciones, idCliente
                               FROM SOLICITUD
                               ORDER BY idSolicitud";
                SqlCommand comando = new SqlCommand(sql, conexion);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        solicitudes.Add(new Solicitud
                        {
                            IdSolicitud = Convert.ToInt32(lector["idSolicitud"]),
                            FechaSolicitud = Convert.ToDateTime(lector["fechaSolicitud"]),
                            EstadoSolicitud = Convert.ToString(lector["estadoSolicitud"]),
                            Observaciones = Convert.ToString(lector["observaciones"]),
                            IdCliente = Convert.ToInt32(lector["idCliente"])
                        });
                    }
                }
            }
            return solicitudes;
        }
        public void Agregar(Solicitud solicitud)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"INSERT INTO SOLICITUD(fechaSolicitud, estadoSolicitud, observaciones, idCliente)
                               VALUES (@fecha, @estado, @observaciones, @idCliente)";
                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@fecha", solicitud.FechaSolicitud);
                comando.Parameters.AddWithValue("@estado", solicitud.EstadoSolicitud);
                comando.Parameters.AddWithValue("@observaciones", (object)solicitud.Observaciones ?? DBNull.Value);
                comando.Parameters.AddWithValue("@idCliente", solicitud.IdCliente);
                comando.ExecuteNonQuery();
            }
        }
        public void CambiarEstado(int idSolicitud, string estado)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"UPDATE SOLICITUD
                       SET estadoSolicitud = @estado
                       WHERE idSolicitud = @idSolicitud";
                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@estado", estado);
                comando.Parameters.AddWithValue("@idSolicitud", idSolicitud);
                comando.ExecuteNonQuery();
            }
        }
    }
}
