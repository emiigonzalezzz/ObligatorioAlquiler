using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IEquipoPorCantidadServicio{
        void Registrar(EquipoPorCantidad equipo);
        void Modificar(EquipoPorCantidad equipo);
        EquipoPorCantidad ObtenerPorId(int id);
    }
}
