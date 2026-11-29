using System;
using System.Collections.Generic;
using System.Text;
using Entidades;
 
namespace AccesoDatos{
    public interface IEquipamientoRepositorio{
        int Agregar(Equipamiento equipo);
        int AgregarCompleto(   
            Equipamiento equipo,
            EquipoIndividualizable individualizable,
            EquipoPorCantidad porCantidad);
        void Modificar(Equipamiento equipo);
        void ModificarCompleto(
            Equipamiento equipo,
            EquipoIndividualizable individualizable,
            EquipoPorCantidad porCantidad);
        Equipamiento ObtenerPorId(int id);
        List<Equipamiento> ObtenerTodos();
    }
}
