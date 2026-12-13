using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IReservaEquipoRepositorio{
        List<ReservaEquipo> ObtenerPorContratacion(int idContratacion);
        void Agregar(ReservaEquipo reserva);
        bool EstaDisponible(int idEquipamiento, DateTime fechaDesde, DateTime fechaHasta);
        void Sustituir(int idReserva, int idNuevoEquipamiento);
    }
}
