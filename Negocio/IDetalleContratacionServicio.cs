using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IDetalleContratacionServicio{
        List<DetalleContratacion> ListarPorContratacion(int idContratacion);
        void Agregar(DetalleContratacion detalle);
    }
}
