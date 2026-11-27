using System;
using System.Collections.Generic;
using System.Text;
using AccesoDatos;
using Entidades;
namespace Negocio
{
    public class ClienteServicio : IClienteServicio
    {
        private IClienteRepositorio repositorio;

        public ClienteServicio()
        {
            repositorio = new ClienteRepositorio();
        }

        public int Registrar(Cliente cliente)
        {
            ValidarCliente(cliente);

            if (cliente.TipoCliente == "Particular")
            {
                if (string.IsNullOrWhiteSpace(cliente.Documento))
                    throw new ReglaNegocioException("Debe ingresar el documento.");
            }
            else if (cliente.TipoCliente == "Empresa")
            {
                if (string.IsNullOrWhiteSpace(cliente.RazonSocial) ||
                    string.IsNullOrWhiteSpace(cliente.RUT))
                    throw new ReglaNegocioException("Debe ingresar la razón social y el RUT.");
            }

            return repositorio.Agregar(cliente);
        }

        public void Modificar(Cliente cliente)
        {
            if (cliente.IdCliente <= 0)
                throw new ReglaNegocioException("El cliente no es válido.");

            ValidarCliente(cliente);

            repositorio.Modificar(cliente);
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ReglaNegocioException("El identificador no es válido.");

            repositorio.Desactivar(id);
        }

        public Cliente ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ReglaNegocioException("El identificador no es válido.");

            return repositorio.ObtenerPorId(id);
        }

        public List<Cliente> Listar()
        {
            return repositorio.ListarActivos();
        }

        private void ValidarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ReglaNegocioException("El cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ReglaNegocioException("Debe ingresar el nombre.");

            if (string.IsNullOrWhiteSpace(cliente.TipoCliente))
                throw new ReglaNegocioException("Debe seleccionar el tipo de cliente.");

            if (cliente.TipoCliente != "Particular" &&
                cliente.TipoCliente != "Empresa" &&
                cliente.TipoCliente != "Organizacion" &&
                cliente.TipoCliente != "Organización")
            {
                throw new ReglaNegocioException("El tipo de cliente no es válido.");
            }
        }
    }
}
