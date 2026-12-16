using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IReporteCuentasPorCobrarRepositorio{
        List<ReporteCuentasPorCobrar> ObtenerReporte();
    }
}
