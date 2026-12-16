using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IReporteDisponibilidadEquipamientoServicio{
        List<ReporteDisponibilidadEquipamiento> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin);
    }
}
