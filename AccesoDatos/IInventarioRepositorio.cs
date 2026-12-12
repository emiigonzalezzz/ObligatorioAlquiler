using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace AccesoDatos{
    public interface IInventarioRepositorio{
        List<Inventario>ObtenerTodos(int? idDeposito, int? idTipo);
        void CambiarEstado(int idEquipamiento, string estado);
    }
}
