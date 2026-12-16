using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ReporteIncidenciasDevolucionesServicio : IReporteIncidenciasDevolucionesServicio{
        private IReporteIncidenciasDevolucionesRepositorio repositorio;
        public ReporteIncidenciasDevolucionesServicio(){
            repositorio = new ReporteIncidenciasDevolucionesRepositorio();
        }
        public List<ReporteIncidenciasDevoluciones> ObtenerReporte(){
            return repositorio.ObtenerReporte();
        }
    }
}
