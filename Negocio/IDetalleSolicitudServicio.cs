using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IDetalleSolicitudServicio{
        List<DetalleSolicitud> ListarPorSolicitud(int idSolicitud);
        void Agregar(DetalleSolicitud detalle);
    }
}
