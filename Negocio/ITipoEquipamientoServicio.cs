using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio
{
    public interface ITipoEquipamientoServicio{
        int Registrar(TipoEquipamiento tipo);
        void Modificar(TipoEquipamiento tipo);
        TipoEquipamiento ObtenerPorId(int id);
        List<TipoEquipamiento> Listar();
    }
}
