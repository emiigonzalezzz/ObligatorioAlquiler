using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IEquipoIndividualizableServicio{
        void Registrar(EquipoIndividualizable equipo);
        void Modificar(EquipoIndividualizable equipo);
        EquipoIndividualizable ObtenerPorId(int id);
    }
}
