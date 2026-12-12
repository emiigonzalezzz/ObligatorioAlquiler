using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
        public interface ISolicitudRepositorio{
            List<Solicitud> ObtenerTodos();
        void Agregar(Solicitud solicitud);
        void CambiarEstado(int idSolicitud, string estado);
    }
}

