using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IReporteContratacionesClienteRepositorio{
        List<ReporteContratacionesCliente> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin);
    }
}
