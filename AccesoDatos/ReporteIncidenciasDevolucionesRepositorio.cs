using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ReporteIncidenciasDevolucionesRepositorio : IReporteIncidenciasDevolucionesRepositorio{
        public List<ReporteIncidenciasDevoluciones> ObtenerReporte(){
            List<ReporteIncidenciasDevoluciones> lista = new List<ReporteIncidenciasDevoluciones>();
            string consulta = @"
            WITH Incidencias AS(
            SELECT D.idEquipamiento,
            COUNT(D.idDetalleDevolucion) AS CantidadDevolucionesConIncidencias,
            CASE
            WHEN SUM(CASE WHEN D.faltante > 0 THEN 1 ELSE 0 END) > 0
            AND SUM(CASE WHEN D.dañoDetectado IS NOT NULL
            AND LTRIM(RTRIM(D.dañoDetectado)) <> '' THEN 1 ELSE 0 END) > 0
            THEN 'Daño y faltante'
            WHEN SUM(CASE WHEN D.faltante > 0 THEN 1 ELSE 0 END) > 0
            THEN 'Faltante'
            ELSE 'Daño'
            END AS TipoIncidencia
            FROM DETALLE_DEVOLUCION D
            WHERE D.faltante > 0
            OR D.estadoRecibido = 'Con daños'
            OR (D.dañoDetectado IS NOT NULL
            AND LTRIM(RTRIM(D.dañoDetectado)) <> '')
            GROUP BY D.idEquipamiento
            ),
            ContratosPorEquipamiento AS(
            SELECT DISTINCT D.idEquipamiento, DEV.idContratacion
            FROM DETALLE_DEVOLUCION D
            INNER JOIN DEVOLUCION DEV
            ON D.idDevolucion = DEV.idDevolucion
            WHERE D.faltante > 0
            OR D.estadoRecibido = 'Con daños'
            OR (D.dañoDetectado IS NOT NULL
            AND LTRIM(RTRIM(D.dañoDetectado)) <> '')
            ),
            Cargos AS(
            SELECT idContratacion,
            SUM(importe) AS TotalCargos
            FROM CARGO_ADICIONAL
            GROUP BY idContratacion
            )
            SELECT E.nombre AS Equipamiento, I.CantidadDevolucionesConIncidencias, I.TipoIncidencia,
            SUM(ISNULL(C.TotalCargos, 0)) AS CargosAdicionales
            FROM Incidencias I
            INNER JOIN EQUIPAMIENTO E
            ON I.idEquipamiento = E.idEquipamiento
            LEFT JOIN ContratosPorEquipamiento CE
            ON I.idEquipamiento = CE.idEquipamiento
            LEFT JOIN Cargos C
            ON CE.idContratacion = C.idContratacion
            GROUP BY E.idEquipamiento, E.nombre, I.CantidadDevolucionesConIncidencias, I.TipoIncidencia
            UNION ALL
            SELECT 'Sin incidencia asociada' AS Equipamiento, 0 AS CantidadDevolucionesConIncidencias,'Cargo adicional' AS TipoIncidencia,
            SUM(C.importe) AS CargosAdicionales
            FROM CARGO_ADICIONAL C
            WHERE NOT EXISTS(
            SELECT 1
            FROM ContratosPorEquipamiento CE
            WHERE CE.idContratacion = C.idContratacion
            )
            HAVING SUM(C.importe) > 0
            ORDER BY Equipamiento;
            ";
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        while (lector.Read()){
                            ReporteIncidenciasDevoluciones reporte = new ReporteIncidenciasDevoluciones();
                            reporte.Equipamiento = lector["Equipamiento"].ToString();
                            reporte.CantidadDevolucionesConIncidencias = Convert.ToInt32(lector["CantidadDevolucionesConIncidencias"]);
                            reporte.TipoIncidencia = lector["TipoIncidencia"].ToString();
                            reporte.CargosAdicionales = Convert.ToDecimal(lector["CargosAdicionales"]);
                            lista.Add(reporte);
                        }
                    }
                }
            }
            return lista;
        }
    }
}
