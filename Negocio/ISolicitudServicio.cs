using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface ISolicitudServicio{
        List<Solicitud> Listar();
        void Agregar(Solicitud solicitud);
        void CambiarEstado(int idSolicitud, string estado);
    }
}
