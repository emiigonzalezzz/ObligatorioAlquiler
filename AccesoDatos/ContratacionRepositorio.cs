using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos
{
    public class ContratacionRepositorio : IContratacionRepositorio
    {
        public List<Contratacion> ObtenerTodos()
        {
            List<Contratacion> contrataciones = new List<Contratacion>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string sql = @"SELECT idContratacion, fechaContratacion,estadoContratacion, fechaInicioAlquiler,fechaFinAlquiler, idSolicitud
                               FROM CONTRATACION
                               ORDER BY idContratacion";
                SqlCommand comando = new SqlCommand(sql, conexion);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        contrataciones.Add(new Contratacion
                        {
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
        public void Agregar(Contratacion contratacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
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
                    string sqlContratacion = @"INSERT INTO CONTRATACION(fechaContratacion, estadoContratacion, fechaInicioAlquiler, fechaFinAlquiler, idSolicitud)
                VALUES(@fecha, @estado, @fechaInicio, @fechaFin, @idSolicitud);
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
        public void AceptarSolicitudCompleta(
        Contratacion contratacion,
        List<DetalleContratacion> detalles,
        List<ReservaEquipo> reservas)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try
                {
                    string sqlContratacion = @"
                INSERT INTO CONTRATACION
                (fechaContratacion, estadoContratacion, fechaInicioAlquiler,fechaFinAlquiler, idSolicitud)
                VALUES(@fecha, @estado, @fechaInicio, @fechaFin, @idSolicitud);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    SqlCommand comandoContratacion = new SqlCommand(sqlContratacion, conexion, transaccion);
                    comandoContratacion.Parameters.AddWithValue("@fecha", contratacion.FechaContratacion);
                    comandoContratacion.Parameters.AddWithValue("@estado", contratacion.EstadoContratacion);
                    comandoContratacion.Parameters.AddWithValue("@fechaInicio", contratacion.FechaInicioAlquiler);
                    comandoContratacion.Parameters.AddWithValue("@fechaFin", contratacion.FechaFinAlquiler);
                    comandoContratacion.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                    int idContratacion = Convert.ToInt32(comandoContratacion.ExecuteScalar());
                    contratacion.IdContratacion = idContratacion;
                    string sqlSolicitud = @"
                UPDATE SOLICITUD
                SET estadoSolicitud = 'Aceptada'
                WHERE idSolicitud = @idSolicitud";
                    SqlCommand comandoSolicitud = new SqlCommand(sqlSolicitud, conexion, transaccion);
                    comandoSolicitud.Parameters.AddWithValue("@idSolicitud", contratacion.IdSolicitud);
                    comandoSolicitud.ExecuteNonQuery();
                    foreach (DetalleContratacion detalle in detalles)
                    {
                        string sqlDetalle = @"
                    INSERT INTO DETALLE_CONTRATACION
                    (cantidadContratada, precioUnitarioAcordado,
                     idContratacion, idEquipamiento, idTarifa)
                    VALUES
                    (@cantidad, @precio, @idContratacion, @idEquipamiento, @idTarifa)";
                        SqlCommand comandoDetalle = new SqlCommand(sqlDetalle, conexion, transaccion);
                        comandoDetalle.Parameters.AddWithValue("@cantidad", detalle.CantidadContratada);
                        comandoDetalle.Parameters.AddWithValue("@precio", detalle.PrecioUnitarioAcordado);
                        comandoDetalle.Parameters.AddWithValue("@idContratacion", idContratacion);
                        comandoDetalle.Parameters.AddWithValue("@idEquipamiento", detalle.IdEquipamiento);
                        comandoDetalle.Parameters.AddWithValue("@idTarifa", detalle.IdTarifa);
                        comandoDetalle.ExecuteNonQuery();
                    }
                    foreach (ReservaEquipo reserva in reservas)
                    {
                        string sqlDisponibilidad = @"
                    SELECT COUNT(*)
                    FROM EQUIPAMIENTO e
                    WHERE e.idEquipamiento = @idEquipamiento
                    AND e.estado = 'Disponible'
                    AND NOT EXISTS (
                        SELECT 1
                        FROM RESERVA_EQUIPO r
                        WHERE r.idEquipamiento = e.idEquipamiento
                        AND r.estadoReserva <> 'Cancelada'
                        AND @fechaDesde <= r.fechaHasta
                        AND @fechaHasta >= r.fechaDesde
                    )";
                        SqlCommand comandoDisponibilidad = new SqlCommand(sqlDisponibilidad, conexion, transaccion);
                        comandoDisponibilidad.Parameters.AddWithValue("@idEquipamiento", reserva.IdEquipamiento);
                        comandoDisponibilidad.Parameters.AddWithValue("@fechaDesde", reserva.FechaDesde);
                        comandoDisponibilidad.Parameters.AddWithValue("@fechaHasta", reserva.FechaHasta);
                        int disponible = Convert.ToInt32(comandoDisponibilidad.ExecuteScalar());
                        if (disponible == 0)throw new Exception("Uno de los equipos individualizados ya no está disponible.");
                        string sqlReserva = @"
                        INSERT INTO RESERVA_EQUIPO(fechaDesde, fechaHasta, estadoReserva, idEquipamiento,idContratacion, idEquipamientoContratado)
                        VALUES(@fechaDesde, @fechaHasta, @estado, @idEquipamiento,@idContratacion, @idEquipamientoContratado)";
                        SqlCommand comandoReserva = new SqlCommand(sqlReserva, conexion, transaccion);
                        comandoReserva.Parameters.AddWithValue("@fechaDesde", reserva.FechaDesde);
                        comandoReserva.Parameters.AddWithValue("@fechaHasta", reserva.FechaHasta);
                        comandoReserva.Parameters.AddWithValue("@estado", reserva.EstadoReserva);
                        comandoReserva.Parameters.AddWithValue("@idEquipamiento", reserva.IdEquipamiento);
                        comandoReserva.Parameters.AddWithValue("@idContratacion", idContratacion);
                        comandoReserva.Parameters.AddWithValue("@idEquipamientoContratado", reserva.IdEquipamiento);
                        comandoReserva.ExecuteNonQuery();
                        string sqlActualizarEquipo = @"
                        UPDATE EQUIPAMIENTO
                        SET estado = 'Reservado'
                        WHERE idEquipamiento = @idEquipamiento
                        AND estado = 'Disponible'";
                        SqlCommand comandoActualizar = new SqlCommand(sqlActualizarEquipo, conexion, transaccion);
                        comandoActualizar.Parameters.AddWithValue("@idEquipamiento", reserva.IdEquipamiento);
                        if (comandoActualizar.ExecuteNonQuery() == 0)throw new Exception("No se pudo reservar el equipo seleccionado.");
                    }
                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }
        public void Cancelar(Contratacion contratacion)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try
                {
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
                    string sqlReservas = @"UPDATE RESERVA_EQUIPO
                       SET estadoReserva = 'Cancelada'
                       WHERE idContratacion = @idContratacion";
                    SqlCommand comandoReservas = new SqlCommand(sqlReservas, conexion, transaccion);
                    comandoReservas.Parameters.AddWithValue("@idContratacion", contratacion.IdContratacion);
                    comandoReservas.ExecuteNonQuery();

                    string sqlLiberarEquipos = @"
                        UPDATE EQUIPAMIENTO
                        SET estado = 'Disponible'
                        WHERE estado = 'Reservado'
                        AND idEquipamiento IN (
                        SELECT idEquipamiento
                        FROM RESERVA_EQUIPO
                        WHERE idContratacion = @idContratacion
                        )
                        AND NOT EXISTS (SELECT 1
                        FROM RESERVA_EQUIPO r
                        WHERE r.idEquipamiento = EQUIPAMIENTO.idEquipamiento
                        AND r.estadoReserva <> 'Cancelada'
                        )";
                    SqlCommand comandoLiberar = new SqlCommand(sqlLiberarEquipos, conexion, transaccion);
                    comandoLiberar.Parameters.AddWithValue("@idContratacion", contratacion.IdContratacion);
                    comandoLiberar.ExecuteNonQuery();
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
}
