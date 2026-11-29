using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class DepositoRepositorio : IDepositoRepositorio
    {
        public int Agregar(Deposito deposito)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO DEPOSITO (nombre, direccion)
                    OUTPUT INSERTED.idDeposito
                    VALUES (@nombre, @direccion)";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", deposito.Nombre);
                    comando.Parameters.AddWithValue("@direccion", deposito.Direccion);
                    conexion.Open();
                    return (int)comando.ExecuteScalar();
                }
            }
        }
        public void Modificar(Deposito deposito)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE DEPOSITO
                    SET nombre = @nombre,
                        direccion = @direccion
                    WHERE idDeposito = @idDeposito";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", deposito.Nombre);
                    comando.Parameters.AddWithValue("@direccion", deposito.Direccion);
                    comando.Parameters.AddWithValue("@idDeposito", deposito.IdDeposito);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public Deposito ObtenerPorId(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idDeposito, nombre, direccion
                    FROM DEPOSITO
                    WHERE idDeposito = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new Deposito
                            {
                                IdDeposito = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Direccion = lector.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }
        public List<Deposito> ObtenerTodos()
        {
            List<Deposito> depositos = new List<Deposito>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                string consulta = @"
                    SELECT idDeposito, nombre, direccion
                    FROM DEPOSITO
                    ORDER BY idDeposito";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Deposito deposito = new Deposito
                            {
                                IdDeposito = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Direccion = lector.GetString(2)
                            };
                            depositos.Add(deposito);
                        }
                    }
                }
            }
            return depositos;
        }
    }
}
