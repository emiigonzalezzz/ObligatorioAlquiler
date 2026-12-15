using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class DetalleDevolucionRepositorio : IDetalleDevolucionRepositorio
    {
        public List<DetalleDevolucion> ObtenerTodos()
        {
            List<DetalleDevolucion> detalles = new List<DetalleDevolucion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"SELECT idDetalleDevolucion, estadoRecibido,dañoDetectado, faltante, cantidadRecibida,observaciones, idDevolucion, idEquipamiento
                                  FROM DETALLE_DEVOLUCION";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    DetalleDevolucion detalle = new DetalleDevolucion();
                    detalle.IdDetalleDevolucion = Convert.ToInt32(lector["idDetalleDevolucion"]);
                    detalle.EstadoRecibido = lector["estadoRecibido"].ToString();
                    detalle.DañoDetectado = lector["dañoDetectado"] == DBNull.Value
                    ? null : lector["dañoDetectado"].ToString();
                    detalle.Faltante = Convert.ToInt32(lector["faltante"]);
                    detalle.CantidadRecibida = Convert.ToInt32(lector["cantidadRecibida"]);
                    detalle.Observaciones = lector["observaciones"] == DBNull.Value
                    ? null : lector["observaciones"].ToString();
                    detalle.IdDevolucion = Convert.ToInt32(lector["idDevolucion"]);
                    detalle.IdEquipamiento = Convert.ToInt32(lector["idEquipamiento"]);
                    detalles.Add(detalle);
                }
            }
            return detalles;
        }
        public void Agregar(DetalleDevolucion detalle)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"INSERT INTO DETALLE_DEVOLUCION(estadoRecibido, dañoDetectado, faltante,cantidadRecibida, observaciones,idDevolucion, idEquipamiento)
                                  VALUES(@estadoRecibido, @dañoDetectado, @faltante,@cantidadRecibida, @observaciones,@idDevolucion, @idEquipamiento)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@estadoRecibido", detalle.EstadoRecibido);
                comando.Parameters.AddWithValue("@dañoDetectado", (object)detalle.DañoDetectado ?? DBNull.Value);
                comando.Parameters.AddWithValue("@faltante", detalle.Faltante);
                comando.Parameters.AddWithValue("@cantidadRecibida", detalle.CantidadRecibida);
                comando.Parameters.AddWithValue("@observaciones", (object)detalle.Observaciones ?? DBNull.Value);
                comando.Parameters.AddWithValue("@idDevolucion", detalle.IdDevolucion);
                comando.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                comando.ExecuteNonQuery();
            }
        }
    }
}
