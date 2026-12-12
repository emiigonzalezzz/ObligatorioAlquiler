using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class SolicitudServicio : ISolicitudServicio{
        private ISolicitudRepositorio repositorio;
        public SolicitudServicio(){
            repositorio = new SolicitudRepositorio();
        }
        public List<Solicitud> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Solicitud solicitud){
            if (solicitud == null){
                throw new Exception("La solicitud no puede ser nula.");
            }
            if (solicitud.IdCliente <= 0){
                throw new Exception("Debe seleccionar un cliente.");
            }
            repositorio.Agregar(solicitud);
        }
        public void CambiarEstado(int idSolicitud, string estado){
            if (idSolicitud <= 0)throw new ReglaNegocioException("Debe seleccionar una solicitud.");
            if (string.IsNullOrWhiteSpace(estado))throw new ReglaNegocioException("El estado es obligatorio.");
            repositorio.CambiarEstado(idSolicitud, estado);
        }
    }
}
