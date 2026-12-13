using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IContratacionRepositorio{
        List<Contratacion> ObtenerTodos();
        void Agregar(Contratacion contratacion);
        void AceptarSolicitud(Contratacion contratacion);
        void AceptarSolicitudCompleta(
        Contratacion contratacion,
        List<DetalleContratacion> detalles,
        List<ReservaEquipo> reservas);
        void Cancelar(Contratacion contratacion);
    }
}
