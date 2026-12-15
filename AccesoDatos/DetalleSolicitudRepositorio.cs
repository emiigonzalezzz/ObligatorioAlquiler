using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class DetalleSolicitudRepositorio : IDetalleSolicitudRepositorio
    {
        public List<DetalleSolicitud> ObtenerPorSolicitud(int idSolicitud)
        {
            List<DetalleSolicitud> detalles = new List<DetalleSolicitud>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    SELECT idDetalle, cantidadSolicitada, observaciones,idSolicitud, idTipoEquipamiento
                    FROM DETALLE_SOLICITUD
                    WHERE idSolicitud = @idSolicitud";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@idSolicitud", idSolicitud);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    DetalleSolicitud detalle = new DetalleSolicitud();
                    detalle.IdDetalle = Convert.ToInt32(lector["idDetalle"]);
                    detalle.CantidadSolicitada = Convert.ToInt32(lector["cantidadSolicitada"]);
                    detalle.Observaciones = lector["observaciones"].ToString();
                    detalle.IdSolicitud = Convert.ToInt32(lector["idSolicitud"]);
                    detalle.IdTipoEquipamiento = Convert.ToInt32(lector["idTipoEquipamiento"]);
                    detalles.Add(detalle);
                }
            }
            return detalles;
        }

        public void Agregar(DetalleSolicitud detalle)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
            INSERT INTO DETALLE_SOLICITUD
            (cantidadSolicitada, observaciones, idSolicitud, idTipoEquipamiento)
            VALUES
            (@cantidad, @observaciones, @idSolicitud, @idTipoEquipamiento)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@cantidad", detalle.CantidadSolicitada);
                comando.Parameters.AddWithValue("@observaciones", detalle.Observaciones);
                comando.Parameters.AddWithValue("@idSolicitud", detalle.IdSolicitud);
                comando.Parameters.AddWithValue("@idTipoEquipamiento", detalle.IdTipoEquipamiento);
                comando.ExecuteNonQuery();
            }
        }
    }
}