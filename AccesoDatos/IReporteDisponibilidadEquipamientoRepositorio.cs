using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IReporteDisponibilidadEquipamientoRepositorio{
        List<ReporteDisponibilidadEquipamiento> ObtenerReporte(DateTime fechaInicio, DateTime fechaFin);
    }
}
