using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class EntregaRepositorio : IEntregaRepositorio
    {
        public List<Entrega> ObtenerTodos()
        {
            List<Entrega> entregas = new List<Entrega>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    SELECT idEntrega, fechaHora, modalidad, lugar, idContratacion
                    FROM ENTREGA";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    Entrega entrega = new Entrega();
                    entrega.IdEntrega = Convert.ToInt32(lector["idEntrega"]);
                    entrega.FechaHora = Convert.ToDateTime(lector["fechaHora"]);
                    entrega.Modalidad = lector["modalidad"].ToString();
                    entrega.Lugar = lector["lugar"].ToString();
                    entrega.IdContratacion = Convert.ToInt32(lector["idContratacion"]);
                    entregas.Add(entrega);
                }
            }
            return entregas;
        }
        public void Agregar(Entrega entrega)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    INSERT INTO ENTREGA(fechaHora, modalidad, lugar, idContratacion)
                    VALUES(@fechaHora, @modalidad, @lugar, @idContratacion)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@fechaHora", entrega.FechaHora);
                comando.Parameters.AddWithValue("@modalidad", entrega.Modalidad);
                comando.Parameters.AddWithValue("@lugar", entrega.Lugar);
                comando.Parameters.AddWithValue("@idContratacion", entrega.IdContratacion);
                comando.ExecuteNonQuery();
            }
        }
    }
}
