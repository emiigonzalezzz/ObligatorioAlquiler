using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IPagoServicio{
        List<Pago> Listar();
        void Agregar(Pago pago);
    }
}
