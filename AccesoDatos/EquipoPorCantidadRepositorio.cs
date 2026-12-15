using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class EquipoPorCantidadRepositorio : IEquipoPorCantidadRepositorio
    {
        public void Agregar(EquipoPorCantidad equipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO EQUIPO_POR_CANTIDAD
                    (idEquipamiento, cantidadTotal)
                    VALUES
                    (@idEquipamiento, @cantidadTotal)";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idEquipamiento", equipo.IdEquipamiento);
                    comando.Parameters.AddWithValue("@cantidadTotal", equipo.CantidadTotal);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Modificar(EquipoPorCantidad equipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE EQUIPO_POR_CANTIDAD
                    SET cantidadTotal = @cantidadTotal
                    WHERE idEquipamiento = @idEquipamiento";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idEquipamiento", equipo.IdEquipamiento);
                    comando.Parameters.AddWithValue("@cantidadTotal", equipo.CantidadTotal);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public EquipoPorCantidad ObtenerPorId(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idEquipamiento, cantidadTotal
                    FROM EQUIPO_POR_CANTIDAD
                    WHERE idEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new EquipoPorCantidad
                            {
                                IdEquipamiento = lector.GetInt32(0),
                                CantidadTotal = lector.GetInt32(1)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
