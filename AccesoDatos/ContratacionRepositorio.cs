using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ContratacionRepositorio : IContratacionRepositorio{
        public List<Contratacion> ObtenerTodos(){
            List<Contratacion> contrataciones = new List<Contratacion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string sql = @"SELECT idContratacion, fechaContratacion,estadoContratacion, fechaInicioAlquiler,fechaFinAlquiler, idSolicitud
                               FROM CONTRATACION
                               ORDER BY idContratacion";
                SqlCommand comando = new SqlCommand(sql, conexion);
                using (SqlDataReader lector = comando.ExecuteReader()){
                    while (lector.Read()){
                    contrataciones.Add(new Contratacion{
                            IdContratacion = Convert.ToInt32(lector["idContratacion"]),
                            FechaContratacion = Convert.ToDateTime(lector["fechaContratacion"]),
                            EstadoContratacion = Convert.ToString(lector["estadoContratacion"]),
                            FechaInicioAlquiler = Convert.ToDateTime(lector["fechaInicioAlquiler"]),
                            FechaFinAlquiler = Convert.ToDateTime(lector["fechaFinAlquiler"]),
                            IdSolicitud = Convert.ToInt32(lector["idSolicitud"])
                        });
                    }
                }
            }
            return contrataciones;
        }
        public void Agregar(Contratacion contratacion){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string sql = @"INSERT INTO CONTRATACION(fechaContratacion, estadoContratacion,fechaInicioAlquiler, fechaFinAlquiler, idSolicitud)
                               VALUES(@fecha, @estado, @fechaInicio, @fechaFin, @idSolicitud)";
                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@fecha", contratacion.FechaContratacion);
                comando.Parameters.AddWithValue("@estado", contratacion.EstadoContratacion);
                comando.Parameters.AddWithValue("@fechaInicio", contratacion.FechaInicioAlquiler);
                comando.Parameters.AddWithValue("@fechaFin", contratacion.FechaFinAlquiler);
                comando.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                comando.ExecuteNonQuery();
            }
        }
        public void AceptarSolicitud(Contratacion contratacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try
                {
                    string sqlContratacion = @"INSERT INTO CONTRATACION
                (fechaContratacion, estadoContratacion, fechaInicioAlquiler, fechaFinAlquiler, idSolicitud)
                VALUES
                (@fecha, @estado, @fechaInicio, @fechaFin, @idSolicitud);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    SqlCommand comandoContratacion = new SqlCommand(sqlContratacion, conexion, transaccion);
                    comandoContratacion.Parameters.AddWithValue("@fecha", contratacion.FechaContratacion);
                    comandoContratacion.Parameters.AddWithValue("@estado", contratacion.EstadoContratacion);
                    comandoContratacion.Parameters.AddWithValue("@fechaInicio", contratacion.FechaInicioAlquiler);
                    comandoContratacion.Parameters.AddWithValue("@fechaFin", contratacion.FechaFinAlquiler);
                    comandoContratacion.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                    int idContratacion = Convert.ToInt32(comandoContratacion.ExecuteScalar());
                    contratacion.IdContratacion = idContratacion;
                    string sqlSolicitud = @"UPDATE SOLICITUD
                                    SET estadoSolicitud = 'Aceptada'
                                    WHERE idSolicitud = @idSolicitud";
                    SqlCommand comandoSolicitud = new SqlCommand(sqlSolicitud, conexion, transaccion);
                    comandoSolicitud.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                    comandoSolicitud.ExecuteNonQuery();
                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }
        public void Cancelar(Contratacion contratacion){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try{
                    string sqlContratacion = @"UPDATE CONTRATACION
                                       SET estadoContratacion = 'Cancelada'
                                       WHERE idContratacion = @idContratacion";
                    SqlCommand comandoContratacion = new SqlCommand(sqlContratacion, conexion, transaccion);
                    comandoContratacion.Parameters.AddWithValue("@idContratacion", contratacion.IdContratacion);
                    comandoContratacion.ExecuteNonQuery();
                    string sqlSolicitud = @"UPDATE SOLICITUD
                                    SET estadoSolicitud = 'Pendiente'
                                    WHERE idSolicitud = @idSolicitud";
                    SqlCommand comandoSolicitud = new SqlCommand(sqlSolicitud, conexion, transaccion);
                    comandoSolicitud.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                    comandoSolicitud.ExecuteNonQuery();
                    transaccion.Commit();
                }
                catch{
                    transaccion.Rollback();
                    throw;
                }
            }
        }
    }
}
