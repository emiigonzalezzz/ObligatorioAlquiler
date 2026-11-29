using System;
using System.Collections.Generic;
using System.Text;
using AccesoDatos;
using Entidades;

namespace Negocio
{
    public class DepositoServicio : IDepositoServicio
    {
        private IDepositoRepositorio repositorio;
        public DepositoServicio(){
            repositorio = new DepositoRepositorio();
        }
        public int Registrar(Deposito deposito){
            ValidarDeposito(deposito);
            return repositorio.Agregar(deposito);
        }
        public void Modificar(Deposito deposito){
            if (deposito == null || deposito.IdDeposito <= 0)
                throw new ReglaNegocioException(
                    "El depósito no es válido.");
            ValidarDeposito(deposito);
            repositorio.Modificar(deposito);
        }
        public Deposito ObtenerPorId(int id){
            if (id <= 0)
                throw new ReglaNegocioException(
                    "El identificador no es válido.");
            return repositorio.ObtenerPorId(id);
        }
        public List<Deposito> Listar(){
            return repositorio.ObtenerTodos();
        }
        private void ValidarDeposito(Deposito deposito){
            if (deposito == null) throw new ReglaNegocioException("El depósito es obligatorio.");
            if (string.IsNullOrWhiteSpace(deposito.Nombre)) throw new ReglaNegocioException("Debe ingresar el nombre del depósito.");
            if (deposito.Nombre.Length > 100) throw new ReglaNegocioException("El nombre no puede superar los 100 caracteres.");
            if (string.IsNullOrWhiteSpace(deposito.Direccion)) throw new ReglaNegocioException("Debe ingresar la dirección del depósito.");
            if (deposito.Direccion.Length > 150) throw new ReglaNegocioException("La dirección no puede superar los 150 caracteres.");
        }
    }
}
