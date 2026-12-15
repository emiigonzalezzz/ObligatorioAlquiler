using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IDetalleDevolucionServicio{
        List<DetalleDevolucion> Listar();
        void Agregar(DetalleDevolucion detalle);
    }
}
