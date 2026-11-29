using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class TipoEquipamientoRepositorio : ITipoEquipamientoRepositorio
    {
        public int Agregar(TipoEquipamiento tipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO TIPO_EQUIPAMIENTO (nombre, descripcion)
                    OUTPUT INSERTED.idTipoEquipamiento
                    VALUES (@nombre, @descripcion)";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", tipo.Nombre);
                    comando.Parameters.AddWithValue("@descripcion", (object)tipo.Descripcion ?? System.DBNull.Value);
                    conexion.Open();
                    return (int)comando.ExecuteScalar();
                }
            }
        }
        public void Modificar(TipoEquipamiento tipo)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE TIPO_EQUIPAMIENTO
                    SET nombre = @nombre, descripcion = @descripcion
                    WHERE idTipoEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", tipo.Nombre);
                    comando.Parameters.AddWithValue("@descripcion", (object)tipo.Descripcion ?? System.DBNull.Value);
                    comando.Parameters.AddWithValue("@id", tipo.IdTipoEquipamiento);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public TipoEquipamiento ObtenerPorId(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idTipoEquipamiento, nombre, descripcion
                    FROM TIPO_EQUIPAMIENTO
                    WHERE idTipoEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new TipoEquipamiento
                            {
                                IdTipoEquipamiento = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }
        public List<TipoEquipamiento> ObtenerTodos()
        {
            List<TipoEquipamiento> tipos = new List<TipoEquipamiento>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idTipoEquipamiento, nombre, descripcion
                    FROM TIPO_EQUIPAMIENTO
                    ORDER BY idTipoEquipamiento";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            TipoEquipamiento tipo = new TipoEquipamiento
                            {
                                IdTipoEquipamiento = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                            };
                            tipos.Add(tipo);
                        }
                    }
                }
            }
            return tipos;
        }
    }
}
