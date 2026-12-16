using Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos
{
    public class MantenimientoRepositorio : IMantenimientoRepositorio
    {
        public List<Mantenimiento> ObtenerTodos()
        {
            List<Mantenimiento> mantenimientos = new List<Mantenimiento>();
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    SELECT idMantenimiento, fecha, motivo,tipoMantenimiento, resultado, costo, idEquipamiento
                    FROM MANTENIMIENTO";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataReader lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    Mantenimiento mantenimiento = new Mantenimiento();
                    mantenimiento.IdMantenimiento = Convert.ToInt32(lector["idMantenimiento"]);
                    mantenimiento.Fecha = Convert.ToDateTime(lector["fecha"]);
                    mantenimiento.Motivo = lector["motivo"].ToString();
                    mantenimiento.TipoMantenimiento = lector["tipoMantenimiento"].ToString();
                    mantenimiento.Resultado = lector["resultado"] == DBNull.Value ? null : lector["resultado"].ToString();
                    mantenimiento.Costo = Convert.ToDecimal(lector["costo"]);
                    mantenimiento.IdEquipamiento = Convert.ToInt32(lector["idEquipamiento"]);
                    mantenimientos.Add(mantenimiento);
                }
            }
            return mantenimientos;
        }
        public void Agregar(Mantenimiento mantenimiento)
        {
            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string consulta = @"
                    INSERT INTO MANTENIMIENTO(fecha, motivo, tipoMantenimiento, resultado, costo, idEquipamiento)
                    VALUES(@fecha, @motivo, @tipoMantenimiento, @resultado, @costo, @idEquipamiento)";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@fecha", mantenimiento.Fecha);
                comando.Parameters.AddWithValue("@motivo", mantenimiento.Motivo);
                comando.Parameters.AddWithValue("@tipoMantenimiento", mantenimiento.TipoMantenimiento);
                comando.Parameters.AddWithValue("@resultado", (object)mantenimiento.Resultado ?? DBNull.Value);
                comando.Parameters.AddWithValue("@costo", mantenimiento.Costo);
                comando.Parameters.AddWithValue("@idEquipamiento", mantenimiento.IdEquipamiento);
                comando.ExecuteNonQuery();
            }
        }
        public void ActualizarResultado(int idMantenimiento, string resultado){
            using (SqlConnection conexion = ConexionBD.ObtenerConexion()){
                conexion.Open();
                string consulta = @"
            UPDATE MANTENIMIENTO
            SET resultado = @resultado
            WHERE idMantenimiento = @idMantenimiento";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@resultado", resultado);
                comando.Parameters.AddWithValue("@idMantenimiento", idMantenimiento);
                comando.ExecuteNonQuery();
            }
        }
    }
}

