using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ReporteContratacionesClienteServicio : IReporteContratacionesClienteServicio{
        private IReporteContratacionesClienteRepositorio repositorio;
        public ReporteContratacionesClienteServicio(){
            repositorio = new ReporteContratacionesClienteRepositorio();
        }
        public List<ReporteContratacionesCliente> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin){
            if (fechaInicio > fechaFin){
                throw new Exception("La fecha de inicio no puede ser posterior a la fecha de fin.");
            }
            return repositorio.ObtenerReporte(fechaInicio, fechaFin);
        }
    }
}
