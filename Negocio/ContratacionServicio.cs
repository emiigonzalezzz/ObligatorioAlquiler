using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class ContratacionServicio : IContratacionServicio{
        private IContratacionRepositorio repositorio;
        public ContratacionServicio(){
            repositorio = new ContratacionRepositorio();
        }
        public List<Contratacion> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Contratacion contratacion){
            if (contratacion == null) throw new ReglaNegocioException("La contratación es obligatoria.");
            if (contratacion.IdSolicitud <= 0) throw new ReglaNegocioException("Debe seleccionar una solicitud.");
            if (contratacion.FechaFinAlquiler < contratacion.FechaInicioAlquiler) throw new ReglaNegocioException("La fecha de fin no puede ser anterior a la fecha de inicio.");
            repositorio.Agregar(contratacion);
        }
        public void AceptarSolicitud(Contratacion contratacion){
            if (contratacion == null) throw new ReglaNegocioException("La contratación es obligatoria.");
            if (contratacion.IdSolicitud <= 0) throw new ReglaNegocioException("Debe seleccionar una solicitud.");
            if (contratacion.FechaFinAlquiler < contratacion.FechaInicioAlquiler) throw new ReglaNegocioException("La fecha de fin no puede ser anterior a la fecha de inicio.");
            contratacion.EstadoContratacion = "Aceptada";
            repositorio.AceptarSolicitud(contratacion);
        }
        public void AceptarSolicitudCompleta(
        Contratacion contratacion,
        List<DetalleContratacion> detalles,
        List<ReservaEquipo> reservas){
            if (contratacion == null)throw new ReglaNegocioException("La contratación es obligatoria.");
            if (contratacion.IdSolicitud <= 0)throw new ReglaNegocioException("Debe seleccionar una solicitud.");
            if (contratacion.FechaFinAlquiler < contratacion.FechaInicioAlquiler)
            if (detalles == null || detalles.Count == 0)throw new ReglaNegocioException("Debe agregar al menos un equipamiento.");
            if (reservas == null)throw new ReglaNegocioException("La lista de reservas es obligatoria.");
            contratacion.EstadoContratacion = "Aceptada";
            repositorio.AceptarSolicitudCompleta(contratacion, detalles, reservas);
        }
        public void Cancelar(Contratacion contratacion){
            if (contratacion == null)throw new ReglaNegocioException("Debe seleccionar una contratación.");
            if (contratacion.IdContratacion <= 0)throw new ReglaNegocioException("La contratación seleccionada no es válida.");
            if (contratacion.EstadoContratacion == "Cancelada")throw new ReglaNegocioException("La contratación ya está cancelada.");
            repositorio.Cancelar(contratacion);
        }
    }
}
