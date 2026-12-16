using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IReporteContratacionesClienteServicio{
        List<ReporteContratacionesCliente> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin);
    }
}
