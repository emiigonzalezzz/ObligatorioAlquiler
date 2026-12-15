using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class DetalleDevolucionServicio : IDetalleDevolucionServicio{
        private IDetalleDevolucionRepositorio repositorio =
            new DetalleDevolucionRepositorio();
        public List<DetalleDevolucion> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(DetalleDevolucion detalle){
            if (detalle == null)throw new Exception("El detalle de devolución es obligatorio.");
            if (detalle.IdDevolucion <= 0)throw new Exception("Debe seleccionar una devolución.");
            if (detalle.IdEquipamiento <= 0)throw new Exception("Debe seleccionar un equipamiento.");
            if (string.IsNullOrWhiteSpace(detalle.EstadoRecibido))throw new Exception("Debe indicar el estado recibido.");
            if (detalle.Faltante < 0)throw new Exception("La cantidad faltante no puede ser negativa.");
            if (detalle.CantidadRecibida < 0)throw new Exception("La cantidad recibida no puede ser negativa.");
            repositorio.Agregar(detalle);
        }
    }
}
