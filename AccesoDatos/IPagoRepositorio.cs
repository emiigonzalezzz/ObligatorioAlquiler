using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IPagoRepositorio{
        List<Pago> ObtenerTodos();
        void Agregar(Pago pago);
    }
}
