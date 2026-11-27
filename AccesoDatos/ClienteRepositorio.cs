using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Entidades;
using Microsoft.Data.SqlClient;
namespace AccesoDatos
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        public int Agregar(Cliente cliente)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        string sql = @"INSERT INTO CLIENTES
                            (nombre, direccion, email, telefono)
                            VALUES (@nombre, @direccion, @email, @telefono);
                            SELECT SCOPE_IDENTITY();";

                        SqlCommand comando = new SqlCommand(
                            sql, conexion, transaccion);

                        comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                        comando.Parameters.AddWithValue("@direccion", (object)cliente.Direccion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@telefono", (object)cliente.Telefono ?? DBNull.Value);

                        int id = Convert.ToInt32(comando.ExecuteScalar());

                        GuardarTipoCliente(cliente, id, conexion, transaccion);

                        transaccion.Commit();

                        return id;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        private void GuardarTipoCliente(
            Cliente cliente,
            int id,
            SqlConnection conexion,
            SqlTransaction transaccion)
        {
            string sql = "";

            if (cliente.TipoCliente == "Particular")
            {
                sql = @"INSERT INTO PARTICULAR (idCliente, documento)
                        VALUES (@id, @documento)";
            }
            else if (cliente.TipoCliente == "Empresa")
            {
                sql = @"INSERT INTO EMPRESAS (idCliente, razonSocial, RUT)
                        VALUES (@id, @razonSocial, @rut)";
            }
            else if (cliente.TipoCliente == "Organizacion" ||
                     cliente.TipoCliente == "Organización")
            {
                sql = @"INSERT INTO ORGANIZACION (idCliente, nombre)
                        VALUES (@id, @nombre)";
            }
            else
            {
                throw new Exception("Tipo de cliente no válido.");
            }

            SqlCommand comando = new SqlCommand(sql, conexion, transaccion);

            comando.Parameters.AddWithValue("@id", id);

            if (cliente.TipoCliente == "Particular")
            {
                comando.Parameters.AddWithValue("@documento", cliente.Documento);
            }
            else if (cliente.TipoCliente == "Empresa")
            {
                comando.Parameters.AddWithValue("@razonSocial", cliente.RazonSocial);
                comando.Parameters.AddWithValue("@rut", cliente.RUT);
            }
            else
            {
                comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
            }

            comando.ExecuteNonQuery();
        }

        public void Modificar(Cliente cliente)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        string sql = @"UPDATE CLIENTES
                            SET nombre = @nombre,
                                direccion = @direccion,
                                email = @email,
                                telefono = @telefono
                            WHERE idCliente = @id";

                        SqlCommand comando = new SqlCommand(
                            sql, conexion, transaccion);

                        comando.Parameters.AddWithValue("@id", cliente.IdCliente);
                        comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                        comando.Parameters.AddWithValue("@direccion", (object)cliente.Direccion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@telefono", (object)cliente.Telefono ?? DBNull.Value);

                        comando.ExecuteNonQuery();

                        string eliminar = @"DELETE FROM PARTICULAR WHERE idCliente = @id;
                                            DELETE FROM EMPRESAS WHERE idCliente = @id;
                                            DELETE FROM ORGANIZACION WHERE idCliente = @id;";

                        SqlCommand borrar = new SqlCommand(
                            eliminar, conexion, transaccion);

                        borrar.Parameters.AddWithValue("@id", cliente.IdCliente);
                        borrar.ExecuteNonQuery();

                        GuardarTipoCliente(
                            cliente, cliente.IdCliente, conexion, transaccion);

                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public Cliente ObtenerPorId(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"SELECT c.*, 
                    p.documento,
                    e.razonSocial,
                    e.RUT,
                    CASE
                        WHEN p.idCliente IS NOT NULL THEN 'Particular'
                        WHEN e.idCliente IS NOT NULL THEN 'Empresa'
                        ELSE 'Organizacion'
                    END AS tipoCliente
                    FROM CLIENTES c
                    LEFT JOIN PARTICULAR p ON c.idCliente = p.idCliente
                    LEFT JOIN EMPRESAS e ON c.idCliente = e.idCliente
                    LEFT JOIN ORGANIZACION o ON c.idCliente = o.idCliente
                    WHERE c.idCliente = @id";

                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@id", id);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                        return CargarCliente(lector);
                }
            }

            return null;
        }

        public List<Cliente> ObtenerTodos()
        {
            return ListarClientes(false);
        }

        public List<Cliente> ListarActivos()
        {
            return ListarClientes(true);
        }

        private List<Cliente> ListarClientes(bool soloActivos)
        {
            List<Cliente> clientes = new List<Cliente>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"SELECT c.*,
                    p.documento,
                    e.razonSocial,
                    e.RUT,
                    CASE
                        WHEN p.idCliente IS NOT NULL THEN 'Particular'
                        WHEN e.idCliente IS NOT NULL THEN 'Empresa'
                        ELSE 'Organizacion'
                    END AS tipoCliente
                    FROM CLIENTES c
                    LEFT JOIN PARTICULAR p ON c.idCliente = p.idCliente
                    LEFT JOIN EMPRESAS e ON c.idCliente = e.idCliente
                    LEFT JOIN ORGANIZACION o ON c.idCliente = o.idCliente";

                if (soloActivos)
                    sql += " WHERE c.activo = 1";

                SqlCommand comando = new SqlCommand(sql, conexion);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        clientes.Add(CargarCliente(lector));
                    }
                }
            }

            return clientes;
        }

        public Cliente ObtenerPorDocumento(string documento)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"SELECT c.*,
                    p.documento,
                    e.razonSocial,
                    e.RUT,
                    CASE
                        WHEN p.idCliente IS NOT NULL THEN 'Particular'
                        WHEN e.idCliente IS NOT NULL THEN 'Empresa'
                        ELSE 'Organizacion'
                    END AS tipoCliente
                    FROM CLIENTES c
                    LEFT JOIN PARTICULAR p ON c.idCliente = p.idCliente
                    LEFT JOIN EMPRESAS e ON c.idCliente = e.idCliente
                    LEFT JOIN ORGANIZACION o ON c.idCliente = o.idCliente
                    WHERE p.documento = @documento OR e.RUT = @documento";

                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@documento", documento);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                        return CargarCliente(lector);
                }
            }

            return null;
        }

        private Cliente CargarCliente(SqlDataReader lector)
        {
            return new Cliente
            {
                IdCliente = Convert.ToInt32(lector["idCliente"]),
                Nombre = Convert.ToString(lector["nombre"]),
                Direccion = Convert.ToString(lector["direccion"]),
                Email = Convert.ToString(lector["email"]),
                Telefono = Convert.ToString(lector["telefono"]),
                Activo = Convert.ToBoolean(lector["activo"]),
                TipoCliente = Convert.ToString(lector["tipoCliente"]),
                Documento = Convert.ToString(lector["documento"]),
                RazonSocial = Convert.ToString(lector["razonSocial"]),
                RUT = Convert.ToString(lector["RUT"])
            };
        }

        public void Desactivar(int id)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string sql = @"UPDATE CLIENTES
                               SET activo = 0
                               WHERE idCliente = @id";

                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@id", id);

                comando.ExecuteNonQuery();
            }
        }
    }
}
