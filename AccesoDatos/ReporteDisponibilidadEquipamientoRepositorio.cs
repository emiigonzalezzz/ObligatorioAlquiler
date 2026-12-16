using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ReporteDisponibilidadEquipamientoRepositorio : IReporteDisponibilidadEquipamientoRepositorio{
        public List<ReporteDisponibilidadEquipamiento> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin){
            List<ReporteDisponibilidadEquipamiento> lista = new List<ReporteDisponibilidadEquipamiento>();
            string consulta = @"
                WITH Totales AS(
                    SELECT D.nombre AS Deposito, T.nombre AS TipoEquipamiento,
                        SUM(
                            CASE
                            WHEN EPC.idEquipamiento IS NOT NULL THEN EPC.cantidadTotal
                            ELSE 1
                            END
                            ) 
                    AS CantidadTotal
                    FROM EQUIPAMIENTO E
                    INNER JOIN DEPOSITO D
                    ON E.idDeposito = D.idDeposito
                    INNER JOIN TIPO_EQUIPAMIENTO T
                    ON E.idTipoEquipamiento = T.idTipoEquipamiento
                    LEFT JOIN EQUIPO_POR_CANTIDAD EPC
                    ON E.idEquipamiento = EPC.idEquipamiento
                    GROUP BY D.nombre, T.nombre
                    ),
                Comprometidos AS(
                    SELECT D.nombre AS Deposito,T.nombre AS TipoEquipamiento,
                    SUM(DC.cantidadContratada) AS CantidadComprometida
                    FROM DETALLE_CONTRATACION DC
                    INNER JOIN CONTRATACION C
                    ON DC.idContratacion = C.idContratacion
                    INNER JOIN EQUIPAMIENTO E
                    ON DC.idEquipamiento = E.idEquipamiento
                    INNER JOIN DEPOSITO D
                    ON E.idDeposito = D.idDeposito
                    INNER JOIN TIPO_EQUIPAMIENTO T
                    ON E.idTipoEquipamiento = T.idTipoEquipamiento
                    INNER JOIN EQUIPO_POR_CANTIDAD EPC
                    ON E.idEquipamiento = EPC.idEquipamiento
                    WHERE C.estadoContratacion = 'Aceptada'
                    AND C.fechaInicioAlquiler <= @fechaFin
                    AND C.fechaFinAlquiler >= @fechaInicio
                    GROUP BY D.nombre, T.nombre
                    UNION ALL
                    SELECT D.nombre AS Deposito,T.nombre AS TipoEquipamiento,
                    COUNT(*) AS CantidadComprometida
                    FROM RESERVA_EQUIPO R
                    INNER JOIN CONTRATACION C
                    ON R.idContratacion = C.idContratacion
                    INNER JOIN EQUIPAMIENTO E
                    ON R.idEquipamiento = E.idEquipamiento
                    INNER JOIN DEPOSITO D
                    ON E.idDeposito = D.idDeposito
                    INNER JOIN TIPO_EQUIPAMIENTO T
                    ON E.idTipoEquipamiento = T.idTipoEquipamiento
                    INNER JOIN EQUIPO_INDIVIDUALIZABLE EI
                    ON E.idEquipamiento = EI.idEquipamiento
                    WHERE R.estadoReserva = 'Activa'
                    AND C.estadoContratacion = 'Aceptada'
                    AND R.fechaDesde <= @fechaFin
                    AND R.fechaHasta >= @fechaInicio
                    GROUP BY D.nombre, T.nombre
                    ),
                ComprometidosAgrupados AS(
                    SELECT Deposito, TipoEquipamiento,
                    SUM(CantidadComprometida) AS CantidadComprometida
                    FROM Comprometidos
                    GROUP BY Deposito, TipoEquipamiento
                    )
                SELECT T.Deposito, T.TipoEquipamiento, T.CantidadTotal,
                ISNULL(C.CantidadComprometida, 0) AS CantidadComprometida, T.CantidadTotal - ISNULL(C.CantidadComprometida, 0) AS CantidadDisponible
                FROM Totales T
                LEFT JOIN ComprometidosAgrupados C
                ON T.Deposito = C.Deposito
                AND T.TipoEquipamiento = C.TipoEquipamiento
                ORDER BY T.Deposito, T.TipoEquipamiento;
                ";
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    comando.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                    comando.Parameters.AddWithValue("@fechaFin", fechaFin);
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        while (lector.Read()){
                            ReporteDisponibilidadEquipamiento reporte = new ReporteDisponibilidadEquipamiento();
                            reporte.Deposito = lector["Deposito"].ToString();
                            reporte.TipoEquipamiento = lector["TipoEquipamiento"].ToString();
                            reporte.CantidadTotal = Convert.ToInt32(lector["CantidadTotal"]);
                            reporte.CantidadComprometida = Convert.ToInt32(lector["CantidadComprometida"]);
                            reporte.CantidadDisponible = Convert.ToInt32(lector["CantidadDisponible"]);
                            lista.Add(reporte);
                        }
                    }
                }
            }
            return lista;
        }
    }
}
