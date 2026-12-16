using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ReporteCuentasPorCobrarServicio : IReporteCuentasPorCobrarServicio{
        private IReporteCuentasPorCobrarRepositorio repositorio;
        public ReporteCuentasPorCobrarServicio(){
            repositorio = new ReporteCuentasPorCobrarRepositorio();
        }
         public List<ReporteCuentasPorCobrar> ObtenerReporte(){
            return repositorio.ObtenerReporte();
        }
    }
}
