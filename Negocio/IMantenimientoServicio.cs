using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IMantenimientoServicio{
        List<Mantenimiento> Listar();
        void Agregar(Mantenimiento mantenimiento);
    }
}
