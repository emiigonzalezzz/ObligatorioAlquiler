using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class ReporteCuentasPorCobrarRepositorio : IReporteCuentasPorCobrarRepositorio{
        public List<ReporteCuentasPorCobrar> ObtenerReporte(){
            List<ReporteCuentasPorCobrar> lista = new List<ReporteCuentasPorCobrar>();
            string consulta = @"
                SELECT
                    C.idContratacion AS IdContratacion,
                    CL.nombre AS Cliente,
                    ISNULL(DC.ImporteTotal, 0) AS ImporteTotalContratado,
                    ISNULL(P.PagosRegistrados, 0) AS PagosRegistrados,
                    ISNULL(DC.ImporteTotal, 0) - ISNULL(P.PagosRegistrados, 0) AS SaldoPendiente
                    FROM CONTRATACION C
                    INNER JOIN SOLICITUD S
                    ON C.idSolicitud = S.idSolicitud
                    INNER JOIN CLIENTES CL
                    ON S.idCliente = CL.idCliente
                    LEFT JOIN(
                    SELECT idContratacion,
                    SUM(cantidadContratada * precioUnitarioAcordado) AS ImporteTotal
                    FROM DETALLE_CONTRATACION
                    GROUP BY idContratacion
                    ) 
                    DC
                    ON C.idContratacion = DC.idContratacion
                   LEFT JOIN
                    (
                    SELECT idContratacion,
                    SUM(importe) AS PagosRegistrados
                    FROM PAGO
                    GROUP BY idContratacion
                    ) 
                    P
                    ON C.idContratacion = P.idContratacion
                    WHERE C.estadoContratacion = 'Aceptada'
                    ORDER BY C.idContratacion;
                    ";
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                using (SqlCommand comando = new SqlCommand(consulta, conexion)){
                    using (SqlDataReader lector = comando.ExecuteReader()){
                        while (lector.Read()){
                        ReporteCuentasPorCobrar reporte = new ReporteCuentasPorCobrar();
                        reporte.IdContratacion = Convert.ToInt32(lector["IdContratacion"]);
                        reporte.Cliente = lector["Cliente"].ToString();
                        reporte.ImporteTotalContratado = Convert.ToDecimal(lector["ImporteTotalContratado"]);
                        reporte.PagosRegistrados = Convert.ToDecimal(lector["PagosRegistrados"]);
                        reporte.SaldoPendiente = Convert.ToDecimal(lector["SaldoPendiente"]);
                        lista.Add(reporte);
                        }
                    }
                }
            }
            return lista;
        }
    }
}
