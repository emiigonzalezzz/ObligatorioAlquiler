using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class EquipoIndividualizableRepositorio : IEquipoIndividualizableRepositorio
    {
        public void Agregar(EquipoIndividualizable equipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO EQUIPO_INDIVIDUALIZABLE
                    (idEquipamiento, numeroSerie, modelo, marca)
                    VALUES
                    (@idEquipamiento, @numeroSerie, @modelo, @marca)";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idEquipamiento", equipo.IdEquipamiento);
                    comando.Parameters.AddWithValue("@numeroSerie", equipo.NumeroSerie);
                    comando.Parameters.AddWithValue("@modelo", (object)equipo.Modelo ?? System.DBNull.Value);
                    comando.Parameters.AddWithValue("@marca", (object)equipo.Marca ?? System.DBNull.Value);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Modificar(EquipoIndividualizable equipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE EQUIPO_INDIVIDUALIZABLE
                    SET numeroSerie = @numeroSerie,
                        modelo = @modelo,
                        marca = @marca
                    WHERE idEquipamiento = @idEquipamiento";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idEquipamiento", equipo.IdEquipamiento);
                    comando.Parameters.AddWithValue("@numeroSerie", equipo.NumeroSerie);
                    comando.Parameters.AddWithValue("@modelo", (object)equipo.Modelo ?? System.DBNull.Value);
                    comando.Parameters.AddWithValue("@marca", (object)equipo.Marca ?? System.DBNull.Value);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public EquipoIndividualizable ObtenerPorId(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idEquipamiento, numeroSerie, modelo, marca
                    FROM EQUIPO_INDIVIDUALIZABLE  
                    WHERE idEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new EquipoIndividualizable
                            {
                                IdEquipamiento = lector.GetInt32(0),
                                NumeroSerie = lector.GetString(1),
                                Modelo = lector.IsDBNull(2) ? null : lector.GetString(2),
                                Marca = lector.IsDBNull(3) ? null : lector.GetString(3)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
