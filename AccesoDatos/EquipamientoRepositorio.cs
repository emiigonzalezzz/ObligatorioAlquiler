using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Entidades;

namespace AccesoDatos{
    public class EquipamientoRepositorio : IEquipamientoRepositorio{
        public int Agregar(Equipamiento equipo){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                string consulta = @"
                    INSERT INTO EQUIPAMIENTO
                    (nombre, descripcion, estado, idTipoEquipamiento, idDeposito)
                    OUTPUT INSERTED.idEquipamiento
                    VALUES (@nombre, @descripcion, @estado, @idTipo, @idDeposito)";
            using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    AgregarParametros(comando, equipo);
                    conexion.Open();
                    return (int)comando.ExecuteScalar();
                }
            }
        }
        public int AgregarCompleto(
            Equipamiento equipo,
            EquipoIndividualizable individualizable,
            EquipoPorCantidad porCantidad)
        {
            ValidarTipoEspecifico(individualizable, porCantidad);
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                SqlTransaction transaccion = null;
                try{
                conexion.Open();
                transaccion = conexion.BeginTransaction();
                string consulta = @"
                        INSERT INTO EQUIPAMIENTO
                        (nombre, descripcion, estado, idTipoEquipamiento, idDeposito)
                        OUTPUT INSERTED.idEquipamiento
                        VALUES
                        (@nombre, @descripcion, @estado, @idTipo, @idDeposito)";
                 int id;
                 using (SqlCommand comando = new SqlCommand(
                        consulta, conexion, transaccion)){
                        AgregarParametros(comando, equipo);
                        id = (int)comando.ExecuteScalar();
                 }
                 if (individualizable != null){
                        InsertarIndividualizable(
                        conexion, transaccion, id, individualizable);
                    }
                    else{
                        InsertarPorCantidad(
                            conexion, transaccion, id, porCantidad);
                    }
                    transaccion.Commit();
                    return id;
                }
                catch{
                    if(transaccion != null)
                        transaccion.Rollback();
                    throw;
                }
            }
        }
        public void Modificar(Equipamiento equipo){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                string consulta = @"
                    UPDATE EQUIPAMIENTO
                    SET nombre = @nombre,
                        descripcion = @descripcion,
                        estado = @estado,
                        idTipoEquipamiento = @idTipo,
                        idDeposito = @idDeposito
                    WHERE idEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    AgregarParametros(comando, equipo);
                    comando.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void ModificarCompleto(
            Equipamiento equipo,
            EquipoIndividualizable individualizable,
            EquipoPorCantidad porCantidad)
        {
            ValidarTipoEspecifico(individualizable, porCantidad);
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                SqlTransaction transaccion = null;
                try{
                    conexion.Open();
                    transaccion = conexion.BeginTransaction();
                    string consulta = @"
                        UPDATE EQUIPAMIENTO
                        SET nombre = @nombre,
                            descripcion = @descripcion,
                            estado = @estado,
                            idTipoEquipamiento = @idTipo,
                            idDeposito = @idDeposito
                        WHERE idEquipamiento = @id";
                    using (SqlCommand comando = new SqlCommand(
                    consulta, conexion, transaccion)){
                        AgregarParametros(comando, equipo);
                        comando.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                        int filas = comando.ExecuteNonQuery();
                        if (filas == 0) throw new Exception("No se encontró el equipamiento.");
                    }
                    if (individualizable != null){
                        using (SqlCommand borrar = new SqlCommand(
                            "DELETE FROM EQUIPO_POR_CANTIDAD WHERE idEquipamiento = @id",conexion, transaccion)){
                            borrar.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                            borrar.ExecuteNonQuery();
                        }
                        using (SqlCommand existe = new SqlCommand("SELECT COUNT(*) FROM EQUIPO_INDIVIDUALIZABLE WHERE idEquipamiento = @id",conexion, transaccion)){
                            existe.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                            int cantidad = (int)existe.ExecuteScalar();
                            if (cantidad > 0){
                                using (SqlCommand actualizar = new SqlCommand(@"
                                    UPDATE EQUIPO_INDIVIDUALIZABLE
                                    SET numeroSerie = @serie,
                                        modelo = @modelo,
                                        marca = @marca
                                    WHERE idEquipamiento = @id",
                                    conexion, transaccion)){
                                    AgregarParametrosIndividualizables(actualizar, equipo.IdEquipamiento, individualizable);
                                    actualizar.ExecuteNonQuery();
                                }
                            }
                            else{
                                InsertarIndividualizable(
                                conexion, transaccion,
                                equipo.IdEquipamiento, individualizable);
                            }
                        }
                    }
                    else{
                        using (SqlCommand borrar = new SqlCommand(
                            "DELETE FROM EQUIPO_INDIVIDUALIZABLE WHERE idEquipamiento = @id",conexion, transaccion)){
                            borrar.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                            borrar.ExecuteNonQuery();
                        }
                        using (SqlCommand existe = new SqlCommand("SELECT COUNT(*) FROM EQUIPO_POR_CANTIDAD WHERE idEquipamiento = @id",conexion, transaccion)){
                            existe.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                            int cantidad = (int)existe.ExecuteScalar();
                            if (cantidad > 0){
                                using (SqlCommand actualizar = new SqlCommand(@"
                                    UPDATE EQUIPO_POR_CANTIDAD
                                    SET cantidadTotal = @cantidad
                                    WHERE idEquipamiento = @id",
                                    conexion, transaccion)){
                                    actualizar.Parameters.AddWithValue("@id", equipo.IdEquipamiento);
                                    actualizar.Parameters.AddWithValue("@cantidad", porCantidad.CantidadTotal);
                                    actualizar.ExecuteNonQuery();
                                }
                            }
                            else{
                                InsertarPorCantidad(
                                conexion, transaccion,
                                equipo.IdEquipamiento, porCantidad);
                            }
                        }
                    }
                    transaccion.Commit();
                }
                catch{
                    if(transaccion != null)
                        transaccion.Rollback();
                    throw;
                }
            }
        }
        public Equipamiento ObtenerPorId(int id){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                string consulta = @"
            SELECT e.idEquipamiento, e.nombre, e.descripcion, e.estado,e.idTipoEquipamiento, e.idDeposito,i.numeroSerie, i.modelo, i.marca,c.cantidadTotal
            FROM EQUIPAMIENTO e
            LEFT JOIN EQUIPO_INDIVIDUALIZABLE i
            ON e.idEquipamiento = i.idEquipamiento
            LEFT JOIN EQUIPO_POR_CANTIDAD c
            ON e.idEquipamiento = c.idEquipamiento
            WHERE e.idEquipamiento = @id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    comando.Parameters.AddWithValue("@id", id);
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        if (lector.Read()){
                            return LeerEquipamiento(lector);
                        }
                    }
                }
            }
            return null;
        }
        public List<Equipamiento> ObtenerTodos(){
            List<Equipamiento> lista = new List<Equipamiento>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                string consulta = @"
            SELECT e.idEquipamiento, e.nombre, e.descripcion, e.estado,e.idTipoEquipamiento, e.idDeposito,i.numeroSerie, i.modelo, i.marca,c.cantidadTotal
            FROM EQUIPAMIENTO e
            LEFT JOIN EQUIPO_INDIVIDUALIZABLE i
            ON e.idEquipamiento = i.idEquipamiento
            LEFT JOIN EQUIPO_POR_CANTIDAD c
            ON e.idEquipamiento = c.idEquipamiento
            ORDER BY e.nombre";
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        while (lector.Read()){
                            Equipamiento equipo = LeerEquipamiento(lector);
                            lista.Add(equipo);
                        }
                    }
                }
            }
            return lista;
        }
        private void AgregarParametros(SqlCommand comando, Equipamiento equipo)
        {
            comando.Parameters.AddWithValue("@nombre", equipo.Nombre);
            comando.Parameters.AddWithValue("@descripcion",
            (object)equipo.Descripcion ?? DBNull.Value);
            comando.Parameters.AddWithValue("@estado", equipo.Estado);
            comando.Parameters.AddWithValue("@idTipo", equipo.IdTipoEquipamiento);
            comando.Parameters.AddWithValue("@idDeposito", equipo.IdDeposito);
        }
        private void InsertarIndividualizable(
            SqlConnection conexion,
            SqlTransaction transaccion,
            int id,
            EquipoIndividualizable equipo)
        {
            using (SqlCommand comando = new SqlCommand(@"
                INSERT INTO EQUIPO_INDIVIDUALIZABLE
                (idEquipamiento, numeroSerie, modelo, marca)
                VALUES (@id, @serie, @modelo, @marca)",
                conexion, transaccion))
            {
                AgregarParametrosIndividualizables(comando, id, equipo);
                comando.ExecuteNonQuery();
            }
        }
        private void AgregarParametrosIndividualizables(
            SqlCommand comando, int id, EquipoIndividualizable equipo){
            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@serie", equipo.NumeroSerie);
            comando.Parameters.AddWithValue("@modelo",
            (object)equipo.Modelo ?? DBNull.Value);
            comando.Parameters.AddWithValue("@marca",
            (object)equipo.Marca ?? DBNull.Value);
        }
        private void InsertarPorCantidad(
            SqlConnection conexion,
            SqlTransaction transaccion,
            int id,
            EquipoPorCantidad equipo){
            using (SqlCommand comando = new SqlCommand(@"
                INSERT INTO EQUIPO_POR_CANTIDAD
                (idEquipamiento, cantidadTotal)
                VALUES (@id, @cantidad)",
                conexion, transaccion)){
                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@cantidad", equipo.CantidadTotal);
                comando.ExecuteNonQuery();
            }
        }
        private void ValidarTipoEspecifico(
            EquipoIndividualizable individualizable,
            EquipoPorCantidad porCantidad){
            if ((individualizable == null && porCantidad == null) ||
                (individualizable != null && porCantidad != null)){
               throw new Exception(
                   "Debe seleccionar un único tipo de equipo.");
            }
        }
        private Equipamiento LeerEquipamiento(SqlDataReader lector){
            Equipamiento equipo = new Equipamiento{
                IdEquipamiento = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2),
                Estado = lector.GetString(3),
                IdTipoEquipamiento = lector.GetInt32(4),
                IdDeposito = lector.GetInt32(5)
            };
            if (!lector.IsDBNull(6)){
                equipo.Individualizable = new EquipoIndividualizable
                {
                    IdEquipamiento = equipo.IdEquipamiento,
                    NumeroSerie = lector.GetString(6),
                    Modelo = lector.IsDBNull(7) ? null : lector.GetString(7),
                    Marca = lector.IsDBNull(8) ? null : lector.GetString(8)
                };
            }
            if (!lector.IsDBNull(9)){
                equipo.PorCantidad = new EquipoPorCantidad{
                    IdEquipamiento = equipo.IdEquipamiento,
                    CantidadTotal = lector.GetInt32(9)
                };
            }
            return equipo;
        }
    }  
}
