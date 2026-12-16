using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos{
    public class DevolucionRepositorio : IDevolucionRepositorio{
        public List<Devolucion> ObtenerTodos(){
            List<Devolucion> devoluciones = new List<Devolucion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string consulta = @"SELECT idDevolucion, fechaHora, estadoGeneral,observaciones, idContratacion
                                    FROM DEVOLUCION";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read()){
                    Devolucion devolucion = new Devolucion();
                    devolucion.IdDevolucion = Convert.ToInt32(lector["idDevolucion"]);
                    devolucion.FechaHora = Convert.ToDateTime(lector["fechaHora"]);
                    devolucion.EstadoGeneral = lector["estadoGeneral"].ToString();
                    devolucion.Observaciones = lector["observaciones"] == DBNull.Value
                    ? null : lector["observaciones"].ToString();
                    devolucion.IdContratacion = Convert.ToInt32(lector["idContratacion"]);
                    devoluciones.Add(devolucion);
                }
            }
            return devoluciones;
        }
        public void Agregar(Devolucion devolucion){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string consulta = @"INSERT INTO DEVOLUCION(fechaHora, estadoGeneral, observaciones, idContratacion)
                                    VALUES(@fechaHora, @estadoGeneral, @observaciones, @idContratacion)";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@fechaHora", devolucion.FechaHora);
                comando.Parameters.AddWithValue("@estadoGeneral", devolucion.EstadoGeneral);
                comando.Parameters.AddWithValue("@observaciones", (object)devolucion.Observaciones ?? DBNull.Value);
                comando.Parameters.AddWithValue("@idContratacion", devolucion.IdContratacion);
                comando.ExecuteNonQuery();
            }
        }
        public void AgregarCompleta(Devolucion devolucion, List<DetalleDevolucion> detalles, List<CargoAdicional> cargos){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try{
                    string consulta = @"INSERT INTO DEVOLUCION(fechaHora, estadoGeneral, observaciones, idContratacion)
                                VALUES(@fechaHora, @estadoGeneral, @observaciones, @idContratacion);
                                SELECT SCOPE_IDENTITY();";
                    SqlCommand comando = new SqlCommand(consulta, conexion, transaccion);
                    comando.Parameters.AddWithValue("@fechaHora", devolucion.FechaHora);
                    comando.Parameters.AddWithValue("@estadoGeneral", devolucion.EstadoGeneral);
                    comando.Parameters.AddWithValue("@observaciones",(object)devolucion.Observaciones ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@idContratacion", devolucion.IdContratacion);
                    int idDevolucion = Convert.ToInt32(comando.ExecuteScalar());
                    foreach (DetalleDevolucion detalle in detalles){
                        string consultaDetalle = @"INSERT INTO DETALLE_DEVOLUCION(estadoRecibido, dañoDetectado, faltante, cantidadRecibida,observaciones, idDevolucion, idEquipamiento)
                    VALUES(@estadoRecibido, @dañoDetectado, @faltante, @cantidadRecibida,@observaciones, @idDevolucion, @idEquipamiento)";
                        SqlCommand comandoDetalle = new SqlCommand(consultaDetalle, conexion, transaccion);
                        comandoDetalle.Parameters.AddWithValue("@estadoRecibido", detalle.EstadoRecibido);
                        comandoDetalle.Parameters.AddWithValue("@dañoDetectado",(object)detalle.DañoDetectado ?? DBNull.Value);
                        comandoDetalle.Parameters.AddWithValue("@faltante", detalle.Faltante);
                        comandoDetalle.Parameters.AddWithValue("@cantidadRecibida", detalle.CantidadRecibida);
                        comandoDetalle.Parameters.AddWithValue("@observaciones",(object)detalle.Observaciones ?? DBNull.Value);
                        comandoDetalle.Parameters.AddWithValue("@idDevolucion", idDevolucion);
                        comandoDetalle.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                        comandoDetalle.ExecuteNonQuery();
                        if (detalle.CantidadRecibida > 0)
                        {
                            string nuevoEstado = "";
                            if (detalle.EstadoRecibido == "En buen estado") nuevoEstado = "Disponible";
                            else if (detalle.EstadoRecibido == "Con daños") nuevoEstado = "En mantenimiento";
                            else if (detalle.EstadoRecibido == "Fuera de servicio") nuevoEstado = "Fuera de servicio";
                            if (nuevoEstado != "")
                            {
                                string actualizarEstado = @"
                        UPDATE EQUIPAMIENTO
                        SET estado = @estado
                        WHERE idEquipamiento = @idEquipamiento
                        AND EXISTS(
                        SELECT 1
                        FROM EQUIPO_INDIVIDUALIZABLE
                        WHERE idEquipamiento = @idEquipamiento
                        )";
                                SqlCommand comandoEstado = new SqlCommand(actualizarEstado, conexion, transaccion);
                                comandoEstado.Parameters.AddWithValue("@estado", nuevoEstado);
                                comandoEstado.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                                comandoEstado.ExecuteNonQuery();
                                string cancelarReserva = @"
                                UPDATE RESERVA_EQUIPO
                                SET estadoReserva = 'Cancelada'
                                WHERE idContratacion = @idContratacion
                                AND idEquipamiento = @idEquipamiento
                                AND estadoReserva = 'Activa'";
                                SqlCommand comandoReserva = new SqlCommand(cancelarReserva, conexion, transaccion);
                                comandoReserva.Parameters.AddWithValue("@idContratacion", devolucion.IdContratacion);
                                comandoReserva.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                                comandoReserva.ExecuteNonQuery();
                                if (nuevoEstado == "Disponible")
                                {
                                    string verificarOtrasReservas = @"
                                UPDATE EQUIPAMIENTO
                                SET estado = 'Reservado'
                                WHERE idEquipamiento = @idEquipamiento
                                AND EXISTS (
                                SELECT 1
                                FROM RESERVA_EQUIPO
                                WHERE idEquipamiento = @idEquipamiento
                                AND estadoReserva = 'Activa'
                                )";
                                    SqlCommand comandoVerificar = new SqlCommand(verificarOtrasReservas, conexion, transaccion);
                                    comandoVerificar.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                                    comandoVerificar.ExecuteNonQuery();
                                }
                            }
                        }
                        foreach (CargoAdicional cargo in cargos)
                        {
                            string consultaCargo = @"
                        INSERT INTO CARGO_ADICIONAL(concepto, importe, fecha, observaciones, idContratacion)
                        VALUES(@concepto, @importe, @fecha, @observaciones, @idContratacion)";
                            SqlCommand comandoCargo = new SqlCommand(consultaCargo, conexion, transaccion);
                            comandoCargo.Parameters.AddWithValue("@concepto", cargo.Concepto);
                            comandoCargo.Parameters.AddWithValue("@importe", cargo.Importe);
                            comandoCargo.Parameters.AddWithValue("@fecha", cargo.Fecha);
                            comandoCargo.Parameters.AddWithValue("@observaciones",(object)cargo.Observaciones ?? DBNull.Value);
                            comandoCargo.Parameters.AddWithValue("@idContratacion", cargo.IdContratacion);
                            comandoCargo.ExecuteNonQuery();
                        }
                    }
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