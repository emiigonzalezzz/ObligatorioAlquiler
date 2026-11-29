using System;
using System.Collections.Generic;
using System.Text;
using Entidades;
namespace Negocio
{
    public interface IDepositoServicio
    {
        int Registrar(Deposito deposito);
        void Modificar(Deposito deposito);
        Deposito ObtenerPorId(int id);
        List<Deposito> Listar();
    }
}
