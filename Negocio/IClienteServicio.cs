using System;
using System.Collections.Generic;
using System.Text;
using Entidades;

namespace Negocio
{
    public interface IClienteServicio
    {
        int Registrar(Cliente cliente);

        void Modificar(Cliente cliente);

        void Desactivar(int id);

        Cliente ObtenerPorId(int id);

        List<Cliente> Listar();
    }
}
