using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ReservaEquipoServicio : IReservaEquipoServicio{
        private IReservaEquipoRepositorio repositorio;
        public ReservaEquipoServicio(){
            repositorio = new ReservaEquipoRepositorio();
        }
        public List<ReservaEquipo> ListarPorContratacion(int idContratacion){
            return repositorio.ObtenerPorContratacion(idContratacion);
        }
        public void Agregar(ReservaEquipo reserva)
        {
            if (reserva == null) throw new ReglaNegocioException("La reserva es obligatoria.");
            if (reserva.IdEquipamiento <= 0) throw new ReglaNegocioException("Debe seleccionar un equipamiento.");
            if (reserva.IdContratacion <= 0) throw new ReglaNegocioException("Debe seleccionar una contratación.");
            if (reserva.FechaHasta < reserva.FechaDesde)
                throw new ReglaNegocioException("La fecha de fin no puede ser anterior a la fecha de inicio.");
            repositorio.Agregar(reserva);
        }
        public bool EstaDisponible(int idEquipamiento, DateTime fechaDesde, DateTime fechaHasta){
            return repositorio.EstaDisponible(idEquipamiento, fechaDesde, fechaHasta);
        }
        public void Sustituir(int idReserva, int idNuevoEquipamiento){
            if (idReserva <= 0)throw new ReglaNegocioException("Debe seleccionar una reserva.");
            if (idNuevoEquipamiento <= 0)throw new ReglaNegocioException("Debe seleccionar una unidad sustituta.");
            repositorio.Sustituir(idReserva, idNuevoEquipamiento);
        }
    }
}
