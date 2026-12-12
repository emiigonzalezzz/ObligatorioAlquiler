using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class DetalleContratacionServicio : IDetalleContratacionServicio{
        private IDetalleContratacionRepositorio repositorio;
        public DetalleContratacionServicio(){
            repositorio = new DetalleContratacionRepositorio();
        }
        public List<DetalleContratacion> ListarPorContratacion(int idContratacion){
            if (idContratacion <= 0)throw new ReglaNegocioException("La contratación no es válida.");
            return repositorio.ObtenerPorContratacion(idContratacion);
        }
        public void Agregar(DetalleContratacion detalle){
            if (detalle == null)throw new ReglaNegocioException("El detalle es obligatorio.");
            if (detalle.CantidadContratada <= 0)throw new ReglaNegocioException("La cantidad contratada debe ser mayor a cero.");
            if (detalle.PrecioUnitarioAcordado < 0)throw new ReglaNegocioException("El precio acordado no puede ser negativo.");
            if (detalle.IdContratacion <= 0 || detalle.IdEquipamiento <= 0 || detalle.IdTarifa <= 0)throw new ReglaNegocioException("Los datos del detalle no son válidos.");
            repositorio.Agregar(detalle);
        }
    }
}
