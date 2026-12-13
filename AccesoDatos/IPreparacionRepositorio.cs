using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos
{
    public interface IPreparacionRepositorio{
        List<Preparacion> ObtenerTodos();
        void Agregar(Preparacion preparacion);
    }
}
