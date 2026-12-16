using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IReporteEquipamientoMasAlquiladoServicio{
        List<ReporteEquipamientoMasAlquilado> ObtenerReporte();
    }
}
