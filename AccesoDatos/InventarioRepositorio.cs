using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class InventarioRepositorio : IInventarioRepositorio
    {
        public List<Inventario> ObtenerTodos(int? idDeposito, int? idTipo)
        {
            List<Inventario> lista = new List<Inventario>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT E.idEquipamiento, E.nombre,
                           T.nombre AS tipoEquipamiento,
                           D.nombre AS deposito,
                           CASE
                           WHEN EI.idEquipamiento IS NOT NULL THEN 'Individualizado'
                           WHEN EC.idEquipamiento IS NOT NULL THEN 'Por cantidad'
                           END AS modalidad,
                           EI.numeroSerie, EI.marca, EI.modelo,
                           E.estado,
                           ISNULL(EC.cantidadTotal, 1) AS cantidad
                           FROM EQUIPAMIENTO E
                           INNER JOIN TIPO_EQUIPAMIENTO T
                           ON E.idTipoEquipamiento = T.idTipoEquipamiento
                           INNER JOIN DEPOSITO D
                           ON E.idDeposito = D.idDeposito
                           LEFT JOIN EQUIPO_INDIVIDUALIZABLE EI
                           ON E.idEquipamiento = EI.idEquipamiento
                           LEFT JOIN EQUIPO_POR_CANTIDAD EC
                           ON E.idEquipamiento = EC.idEquipamiento
                           WHERE (@idDeposito IS NULL OR E.idDeposito = @idDeposito)
                           AND (@idTipo IS NULL OR E.idTipoEquipamiento = @idTipo)
                           ORDER BY E.nombre";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@idDeposito", (object)idDeposito ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@idTipo", (object)idTipo ?? DBNull.Value);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Inventario item = new Inventario
                            {
                                IdEquipamiento = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                TipoEquipamiento = lector.GetString(2),
                                Deposito = lector.GetString(3),
                                Modalidad = lector.GetString(4),
                                NumeroSerie = lector.IsDBNull(5) ? null : lector.GetString(5),
                                Marca = lector.IsDBNull(6) ? null : lector.GetString(6),
                                Modelo = lector.IsDBNull(7) ? null : lector.GetString(7),
                                Estado = lector.GetString(8),
                                Cantidad = lector.GetInt32(9)
                            };
                            lista.Add(item);
                        }
                    }
                }
            }
            return lista;
        }
        public void CambiarEstado(int idEquipamiento, string estado)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE EQUIPAMIENTO
                    SET estado = @estado
                    WHERE idEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);
                    comando.Parameters.AddWithValue("@id", idEquipamiento);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
