using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class PreparacionServicio : IPreparacionServicio{
        private IPreparacionRepositorio repositorio;
        public PreparacionServicio(){
            repositorio = new PreparacionRepositorio();
        }
        public List<Preparacion> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Preparacion preparacion){
            if (preparacion == null)throw new ReglaNegocioException("La preparación es obligatoria.");
            if (preparacion.IdContratacion <= 0)throw new ReglaNegocioException("Debe seleccionar una contratación.");
            if (string.IsNullOrWhiteSpace(preparacion.Estado))throw new ReglaNegocioException("Debe indicar el estado de la preparación.");
            repositorio.Agregar(preparacion);
        }
    }
}
