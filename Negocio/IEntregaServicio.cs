using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IEntregaServicio{
        List<Entrega> Listar();
        void Agregar(Entrega entrega);
    }
}
