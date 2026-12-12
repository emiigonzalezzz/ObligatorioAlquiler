using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class DetalleSolicitudServicio : IDetalleSolicitudServicio{
        private IDetalleSolicitudRepositorio repositorio;
        public DetalleSolicitudServicio(){
            repositorio = new DetalleSolicitudRepositorio();
        }
        public List<DetalleSolicitud> ListarPorSolicitud(int idSolicitud){
            if (idSolicitud <= 0) throw new ReglaNegocioException("La solicitud no es válida.");
            return repositorio.ObtenerPorSolicitud(idSolicitud);
        }
        public void Agregar(DetalleSolicitud detalle){
            if (detalle == null)throw new ReglaNegocioException("El detalle es obligatorio.");
            if (detalle.IdSolicitud <= 0 || detalle.IdTipoEquipamiento <= 0)throw new ReglaNegocioException("Debe seleccionar una solicitud y un tipo de equipamiento.");
            if (detalle.CantidadSolicitada <= 0)throw new ReglaNegocioException("La cantidad solicitada debe ser mayor a cero.");
            repositorio.Agregar(detalle);
        }
    }
}
