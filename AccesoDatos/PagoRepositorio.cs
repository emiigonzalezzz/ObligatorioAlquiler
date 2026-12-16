using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public class PagoRepositorio : IPagoRepositorio{
        public List<Pago> ObtenerTodos(){
            List<Pago> pagos = new List<Pago>();

            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string sql = @"SELECT idPago, importe, fechaPago, idContratacion
                               FROM PAGO
                               ORDER BY idPago";
                SqlCommand comando = new SqlCommand(sql, conexion);
                using (SqlDataReader lector = comando.ExecuteReader()){
                    while (lector.Read()){
                        pagos.Add(new Pago{
                            IdPago = Convert.ToInt32(lector["idPago"]),
                            Importe = Convert.ToDecimal(lector["importe"]),
                            FechaPago = Convert.ToDateTime(lector["fechaPago"]),
                            IdContratacion = Convert.ToInt32(lector["idContratacion"])
                        });
                    }
                }
            }
            return pagos;
        }
        public void Agregar(Pago pago){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string sql = @"INSERT INTO PAGO(importe, fechaPago, idContratacion)
                               VALUES(@importe, @fechaPago, @idContratacion)";
                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@importe", pago.Importe);
                comando.Parameters.AddWithValue("@fechaPago", pago.FechaPago);
                comando.Parameters.AddWithValue("@idContratacion", pago.IdContratacion);
                comando.ExecuteNonQuery();
            }
        }
    }
}
