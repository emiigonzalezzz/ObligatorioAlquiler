using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IEquipamientoServicio{
        int Registrar(Equipamiento equipo);
        void Modificar(Equipamiento equipo);
        void ModificarCompleto(
        Equipamiento equipo,
        EquipoIndividualizable individualizable,
        EquipoPorCantidad porCantidad);

        Equipamiento ObtenerPorId(int id);
        List<Equipamiento> Listar();
    }
}
