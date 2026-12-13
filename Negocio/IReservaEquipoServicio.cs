using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IReservaEquipoServicio{
        List<ReservaEquipo> ListarPorContratacion(int idContratacion);
        void Agregar(ReservaEquipo reserva);
        bool EstaDisponible(int idEquipamiento, DateTime fechaDesde, DateTime fechaHasta);
        void Sustituir(int idReserva, int idNuevoEquipamiento);
    }
}
