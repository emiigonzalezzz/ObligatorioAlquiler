using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IDetalleSolicitudRepositorio{
        List<DetalleSolicitud> ObtenerPorSolicitud(int idSolicitud);
        void Agregar(DetalleSolicitud detalle);
    }
}
