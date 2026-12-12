using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class TarifaServicio : ITarifaServicio{
        private ITarifaRepositorio repositorio;
        public TarifaServicio(){
            repositorio = new TarifaRepositorio();
        }
        public List<Tarifa> Listar(){
            return repositorio.ObtenerTodos();
        }
    }
}
