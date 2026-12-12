using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos
{
    public class TarifaRepositorio : ITarifaRepositorio{
        public List<Tarifa> ObtenerTodos(){
            List<Tarifa> tarifas = new List<Tarifa>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string consulta = @"
                    SELECT idTarifa, precio, modalidad,fechaDesde, fechaHasta, idTipoEquipamiento
                    FROM TARIFA
                    ORDER BY idTarifa";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read()){
                    Tarifa tarifa = new Tarifa();
                    tarifa.IdTarifa = Convert.ToInt32(lector["idTarifa"]);
                    tarifa.Precio = Convert.ToDecimal(lector["precio"]);
                    tarifa.Modalidad = lector["modalidad"].ToString();
                    tarifa.FechaDesde = Convert.ToDateTime(lector["fechaDesde"]);
                    tarifa.FechaHasta = Convert.ToDateTime(lector["fechaHasta"]);
                    tarifa.IdTipoEquipamiento = Convert.ToInt32(lector["idTipoEquipamiento"]);
                    tarifas.Add(tarifa);
                }
            }
            return tarifas;
        }
    }
}
