using System;
using System.Collections.Generic;
using System.Text;
using Entidades;

namespace AccesoDatos
{
    public interface IClienteRepositorio
    {
        int Agregar(Cliente cliente);

        void Modificar(Cliente cliente);

        Cliente ObtenerPorId(int id);

        List<Cliente> ObtenerTodos();

        Cliente ObtenerPorDocumento(string documento);

        List<Cliente> ListarActivos();

        void Desactivar(int id);
    }
}
