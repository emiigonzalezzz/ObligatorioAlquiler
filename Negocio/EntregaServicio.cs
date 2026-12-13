using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class EntregaServicio : IEntregaServicio{
        private IEntregaRepositorio repositorio;
        public EntregaServicio(){
            repositorio = new EntregaRepositorio();
        }
        public List<Entrega> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Entrega entrega){
            if (entrega == null)throw new ReglaNegocioException("La entrega es obligatoria.");
            if (entrega.IdContratacion <= 0)throw new ReglaNegocioException("Debe seleccionar una contratación.");
            if (string.IsNullOrWhiteSpace(entrega.Modalidad))throw new ReglaNegocioException("Debe indicar la modalidad de entrega.");
            if (string.IsNullOrWhiteSpace(entrega.Lugar))throw new ReglaNegocioException("Debe indicar el lugar de entrega.");

            repositorio.Agregar(entrega);
        }
    }
}
