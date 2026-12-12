using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IDetalleContratacionRepositorio{
        List<DetalleContratacion> ObtenerPorContratacion(int idContratacion);
        void Agregar(DetalleContratacion detalle);
    }
}
