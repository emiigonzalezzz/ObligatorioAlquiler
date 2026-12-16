using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace Negocio{
    public class DevolucionServicio : IDevolucionServicio{
        private IDevolucionRepositorio repositorio = new DevolucionRepositorio();
        public List<Devolucion> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Devolucion devolucion){
            if (devolucion == null)throw new Exception("La devolución es obligatoria.");
            if (devolucion.IdContratacion <= 0)throw new Exception("Debe seleccionar una contratación.");
            if (string.IsNullOrWhiteSpace(devolucion.EstadoGeneral))throw new Exception("Debe indicar el estado general.");
            repositorio.Agregar(devolucion);
        }
        public void AgregarCompleta(Devolucion devolucion, List<DetalleDevolucion> detalles, List<CargoAdicional> cargos){
            if (devolucion == null)throw new Exception("La devolución es obligatoria.");
            if (devolucion.IdContratacion <= 0)throw new Exception("Debe seleccionar una contratación.");
            if (string.IsNullOrWhiteSpace(devolucion.EstadoGeneral))throw new Exception("Debe indicar el estado general.");
            if (detalles == null || detalles.Count == 0)throw new Exception("Debe agregar al menos un detalle de devolución.");
            foreach (DetalleDevolucion detalle in detalles){
                if (detalle.IdEquipamiento <= 0)throw new Exception("Hay un equipamiento no válido.");
                if (string.IsNullOrWhiteSpace(detalle.EstadoRecibido))throw new Exception("Todos los detalles deben tener un estado recibido.");
                if (detalle.CantidadRecibida < 0 || detalle.Faltante < 0)throw new Exception("Las cantidades no pueden ser negativas.");
            }
            repositorio.AgregarCompleta(devolucion, detalles, cargos);
        }
    }
}