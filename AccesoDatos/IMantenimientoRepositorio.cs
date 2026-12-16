using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IMantenimientoRepositorio{
        List<Mantenimiento> ObtenerTodos();
        void Agregar(Mantenimiento mantenimiento);
        void ActualizarResultado(int idMantenimiento, string resultado);
    }
}
