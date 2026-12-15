using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class DetalleContratacionRepositorio : IDetalleContratacionRepositorio
    {
        public List<DetalleContratacion> ObtenerPorContratacion(int idContratacion)
        {
            List<DetalleContratacion> detalles = new List<DetalleContratacion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    SELECT idDetalleContratacion, cantidadContratada,precioUnitarioAcordado, idContratacion,idEquipamiento, idTarifa
                    FROM DETALLE_CONTRATACION
                    WHERE idContratacion = @idContratacion";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@idContratacion", idContratacion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    DetalleContratacion detalle = new DetalleContratacion();
                    detalle.IdDetalleContratacion = Convert.ToInt32(lector["idDetalleContratacion"]);
                    detalle.CantidadContratada = Convert.ToInt32(lector["cantidadContratada"]);
                    detalle.PrecioUnitarioAcordado = Convert.ToDecimal(lector["precioUnitarioAcordado"]);
                    detalle.IdContratacion = Convert.ToInt32(lector["idContratacion"]);
                    detalle.IdEquipamiento = Convert.ToInt32(lector["idEquipamiento"]);
                    detalle.IdTarifa = Convert.ToInt32(lector["idTarifa"]);
                    detalles.Add(detalle);
                }
            }
            return detalles;
        }
        public void Agregar(DetalleContratacion detalle)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    INSERT INTO DETALLE_CONTRATACION
                    (cantidadContratada, precioUnitarioAcordado,idContratacion, idEquipamiento, idTarifa)
                    VALUES
                    (@cantidad, @precio, @idContratacion, @idEquipamiento, @idTarifa)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@cantidad", detalle.CantidadContratada);
                comando.Parameters.AddWithValue("@precio", detalle.PrecioUnitarioAcordado);
                comando.Parameters.AddWithValue("@idContratacion", detalle.IdContratacion);
                comando.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                comando.Parameters.AddWithValue("@idTarifa", detalle.IdTarifa);
                comando.ExecuteNonQuery();
            }
        }
    }
}