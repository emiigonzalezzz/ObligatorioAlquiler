using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ReporteEquipamientoMasAlquiladoServicio : IReporteEquipamientoMasAlquiladoServicio{
        private IReporteEquipamientoMasAlquiladoRepositorio repositorio;
        public ReporteEquipamientoMasAlquiladoServicio(){
            repositorio = new ReporteEquipamientoMasAlquiladoRepositorio();
        }
        public List<ReporteEquipamientoMasAlquilado> ObtenerReporte(){
            return repositorio.ObtenerReporte();
        }
    }
}
