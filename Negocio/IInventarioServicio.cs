using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IInventarioServicio{
        List<Inventario> Listar(int? idDeposito, int? idTipo);
        void CambiarEstado(int idEquipamiento, string estado);
    }
}
