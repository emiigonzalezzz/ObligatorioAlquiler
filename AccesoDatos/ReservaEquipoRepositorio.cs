using Entidades;
using Microsoft.Data.SqlClient;

namespace AccesoDatos{
    public class ReservaEquipoRepositorio : IReservaEquipoRepositorio{
        public List<ReservaEquipo> ObtenerPorContratacion(int idContratacion){
            List<ReservaEquipo> reservas = new List<ReservaEquipo>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string consulta = @"
                SELECT idReserva, fechaDesde, fechaHasta, estadoReserva,idEquipamiento, idContratacion, idEquipamientoContratado
                FROM RESERVA_EQUIPO
                WHERE idContratacion = @idContratacion";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@idContratacion", idContratacion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read()){
                    ReservaEquipo reserva = new ReservaEquipo();
                    reserva.IdReserva = Convert.ToInt32(lector["idReserva"]);
                    reserva.FechaDesde = Convert.ToDateTime(lector["fechaDesde"]);
                    reserva.FechaHasta = Convert.ToDateTime(lector["fechaHasta"]);
                    reserva.EstadoReserva = lector["estadoReserva"].ToString();
                    reserva.IdEquipamiento = Convert.ToInt32(lector["idEquipamiento"]);
                    reserva.IdContratacion = Convert.ToInt32(lector["idContratacion"]);
                    reserva.IdEquipamientoContratado = lector["idEquipamientoContratado"] == DBNull.Value ? reserva.IdEquipamiento: Convert.ToInt32(lector["idEquipamientoContratado"]);
                    reservas.Add(reserva);
                }
            }
            return reservas;
        }
        public void Agregar(ReservaEquipo reserva){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try{
                    string actualizarEquipo = @"
                UPDATE EQUIPAMIENTO
                SET estado = 'Reservado'
                WHERE idEquipamiento = @idEquipamiento
                AND estado = 'Disponible'";
                    SqlCommand comandoEquipo = new SqlCommand(actualizarEquipo, conexion, transaccion);
                    comandoEquipo.Parameters.AddWithValue("@idEquipamiento", reserva.IdEquipamiento);
                    int filasActualizadas = comandoEquipo.ExecuteNonQuery();
                    if (filasActualizadas == 0)
                        throw new Exception("El equipo ya no está disponible.");
                    string consulta = @"
                INSERT INTO RESERVA_EQUIPO(fechaDesde, fechaHasta, estadoReserva, idEquipamiento, idContratacion)
                VALUES(@fechaDesde, @fechaHasta, @estado, @idEquipamiento, @idContratacion)";
                    SqlCommand comando = new SqlCommand(consulta, conexion, transaccion);
                    comando.Parameters.AddWithValue("@fechaDesde", reserva.FechaDesde);
                    comando.Parameters.AddWithValue("@fechaHasta", reserva.FechaHasta);
                    comando.Parameters.AddWithValue("@estado", reserva.EstadoReserva);
                    comando.Parameters.AddWithValue("@idEquipamiento", reserva.IdEquipamiento);
                    comando.Parameters.AddWithValue("@idContratacion", reserva.IdContratacion);
                    comando.ExecuteNonQuery();
                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }
        public bool EstaDisponible(int idEquipamiento, DateTime fechaDesde, DateTime fechaHasta)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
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
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@idEquipamiento", idEquipamiento);
                comando.Parameters.AddWithValue("@fechaDesde", fechaDesde);
                comando.Parameters.AddWithValue("@fechaHasta", fechaHasta);
                int resultado = Convert.ToInt32(comando.ExecuteScalar());
                return resultado > 0;
            }
        }
        public void Sustituir(int idReserva, int idNuevoEquipamiento){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();
                try
                {
                    string consultaReserva = @"
                    SELECT fechaDesde, fechaHasta, idEquipamiento,idContratacion, idEquipamientoContratado
                    FROM RESERVA_EQUIPO
                    WHERE idReserva = @idReserva
                    AND estadoReserva = 'Activa'";
                    SqlCommand comandoReserva = new SqlCommand(consultaReserva, conexion, transaccion);
                    comandoReserva.Parameters.AddWithValue("@idReserva", idReserva);
                    SqlDataReader lector = comandoReserva.ExecuteReader();
                    if (!lector.Read()) throw new Exception("No se encontró una reserva activa.");
                    DateTime fechaDesde = Convert.ToDateTime(lector["fechaDesde"]);
                    DateTime fechaHasta = Convert.ToDateTime(lector["fechaHasta"]);
                    int idEquipoAnterior = Convert.ToInt32(lector["idEquipamiento"]);
                    int idContratacion = Convert.ToInt32(lector["idContratacion"]);
                    int idEquipoContratado = lector["idEquipamientoContratado"] == DBNull.Value? idEquipoAnterior : Convert.ToInt32(lector["idEquipamientoContratado"]);
                    lector.Close();
                    if (idEquipoAnterior == idNuevoEquipamiento) throw new Exception("Debe seleccionar una unidad diferente.");
                    string consultaDisponibilidad = @"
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
                    SqlCommand comandoDisponibilidad = new SqlCommand(consultaDisponibilidad, conexion, transaccion);
                    comandoDisponibilidad.Parameters.AddWithValue("@idEquipamiento", idNuevoEquipamiento);
                    comandoDisponibilidad.Parameters.AddWithValue("@fechaDesde", fechaDesde);
                    comandoDisponibilidad.Parameters.AddWithValue("@fechaHasta", fechaHasta);
                    int disponible = Convert.ToInt32(comandoDisponibilidad.ExecuteScalar());
                    if (disponible == 0)throw new Exception("La unidad sustituta no está disponible para esas fechas.");
                    string cancelarReserva = @"
                UPDATE RESERVA_EQUIPO
                SET estadoReserva = 'Cancelada'
                WHERE idReserva = @idReserva";
                    SqlCommand comandoCancelar = new SqlCommand(cancelarReserva, conexion, transaccion);
                    comandoCancelar.Parameters.AddWithValue("@idReserva", idReserva);
                    comandoCancelar.ExecuteNonQuery();
                    string liberarEquipo = @"
                UPDATE EQUIPAMIENTO
                SET estado = 'Disponible'
                WHERE idEquipamiento = @idEquipamiento
                AND NOT EXISTS (
                    SELECT 1
                    FROM RESERVA_EQUIPO
                    WHERE idEquipamiento = @idEquipamiento
                    AND estadoReserva <> 'Cancelada'
                )";
                    SqlCommand comandoLiberar = new SqlCommand(liberarEquipo, conexion, transaccion);
                    comandoLiberar.Parameters.AddWithValue("@idEquipamiento", idEquipoAnterior);
                    comandoLiberar.ExecuteNonQuery();
                    string reservarEquipo = @"
                UPDATE EQUIPAMIENTO
                SET estado = 'Reservado'
                WHERE idEquipamiento = @idEquipamiento
                AND estado = 'Disponible'";
                    SqlCommand comandoReservar = new SqlCommand(reservarEquipo, conexion, transaccion);
                    comandoReservar.Parameters.AddWithValue("@idEquipamiento", idNuevoEquipamiento);
                    if (comandoReservar.ExecuteNonQuery() == 0)throw new Exception("La unidad sustituta dejó de estar disponible.");
                    string insertarReserva = @"
                    INSERT INTO RESERVA_EQUIPO
                    (fechaDesde, fechaHasta, estadoReserva, idEquipamiento,idContratacion, idEquipamientoContratado)
                    VALUES(@fechaDesde, @fechaHasta, 'Activa', @idEquipamiento,@idContratacion, @idEquipamientoContratado)";
                    SqlCommand comandoInsertar = new SqlCommand(insertarReserva, conexion, transaccion);
                    comandoInsertar.Parameters.AddWithValue("@fechaDesde", fechaDesde);
                    comandoInsertar.Parameters.AddWithValue("@fechaHasta", fechaHasta);
                    comandoInsertar.Parameters.AddWithValue("@idEquipamiento", idNuevoEquipamiento);
                    comandoInsertar.Parameters.AddWithValue("@idContratacion", idContratacion);
                    comandoInsertar.Parameters.AddWithValue("@idEquipamientoContratado", idEquipoContratado);
                    comandoInsertar.ExecuteNonQuery();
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
