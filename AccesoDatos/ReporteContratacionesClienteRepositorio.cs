using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ReporteContratacionesClienteRepositorio : IReporteContratacionesClienteRepositorio{
        public List<ReporteContratacionesCliente> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin){
            List<ReporteContratacionesCliente> lista = new List<ReporteContratacionesCliente>();
            string consulta = @"
                SELECT CL.nombre AS Cliente,
                COUNT(DISTINCT C.idContratacion) AS CantidadContrataciones,
                SUM(DC.cantidadContratada * DC.precioUnitarioAcordado) AS ImporteTotalContratado
                FROM CONTRATACION C
                INNER JOIN SOLICITUD S
                ON C.idSolicitud = S.idSolicitud
                INNER JOIN CLIENTES CL
                ON S.idCliente = CL.idCliente
                INNER JOIN DETALLE_CONTRATACION DC
                ON C.idContratacion = DC.idContratacion
                WHERE C.estadoContratacion = 'Aceptada'
                AND C.fechaContratacion >= @fechaInicio
                AND C.fechaContratacion < DATEADD(DAY, 1, @fechaFin)
                GROUP BY CL.idCliente, CL.nombre
                ORDER BY CL.nombre;
            ";
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    comando.Parameters.AddWithValue("@fechaInicio", fechaInicio.Date);
                    comando.Parameters.AddWithValue("@fechaFin", fechaFin.Date);
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        while (lector.Read()){
                            ReporteContratacionesCliente reporte = new ReporteContratacionesCliente();
                            reporte.Cliente = lector["Cliente"].ToString();
                            reporte.CantidadContrataciones = Convert.ToInt32(lector["CantidadContrataciones"]);
                            reporte.ImporteTotalContratado = Convert.ToDecimal(lector["ImporteTotalContratado"]);
                            lista.Add(reporte);
                        }
                    }
                }
            }
            return lista;
        }
    }
}
