using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ReporteEquipamientoMasAlquiladoRepositorio : IReporteEquipamientoMasAlquiladoRepositorio{
        public List<ReporteEquipamientoMasAlquilado> ObtenerReporte(){
            List<ReporteEquipamientoMasAlquilado> reportes = new List<ReporteEquipamientoMasAlquilado>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string sql = @"
                    SELECT T.nombre AS TipoEquipamiento,
                    SUM(DC.cantidadContratada) AS CantidadTotalAlquilada,COUNT(DISTINCT DC.idContratacion) AS CantidadContrataciones
                    FROM DETALLE_CONTRATACION DC
                    INNER JOIN EQUIPAMIENTO E
                    ON DC.idEquipamiento = E.idEquipamiento
                    INNER JOIN TIPO_EQUIPAMIENTO T
                    ON E.idTipoEquipamiento = T.idTipoEquipamiento
                    INNER JOIN CONTRATACION C
                    ON DC.idContratacion = C.idContratacion
                    GROUP BY T.nombre
                    ORDER BY CantidadTotalAlquilada DESC";
                SqlCommand comando = new SqlCommand(sql, conexion);
                using (SqlDataReader lector = comando.ExecuteReader()){
                    while (lector.Read()){
                        reportes.Add(new ReporteEquipamientoMasAlquilado{
                            TipoEquipamiento = lector["TipoEquipamiento"].ToString(),
                            CantidadTotalAlquilada = Convert.ToInt32(lector["CantidadTotalAlquilada"]),
                            CantidadContrataciones = Convert.ToInt32(lector["CantidadContrataciones"])
                        });
                    }
                }
            }
            return reportes;
        }
    }
}
