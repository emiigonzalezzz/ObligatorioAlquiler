using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IPreparacionServicio{
        List<Preparacion> Listar();
        void Agregar(Preparacion preparacion);
    }
}
