using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IEquipoPorCantidadRepositorio{
        void Agregar(EquipoPorCantidad equipo);
        void Modificar(EquipoPorCantidad equipo);
        EquipoPorCantidad ObtenerPorId(int id);
    }
}
