using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IEntregaRepositorio{
        List<Entrega> ObtenerTodos();
        void Agregar(Entrega entrega);
    }
}
