using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IEquipoIndividualizableRepositorio{
        void Agregar(EquipoIndividualizable equipo);
        void Modificar(EquipoIndividualizable equipo);
        EquipoIndividualizable ObtenerPorId(int id);
    }
}
