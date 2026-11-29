using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class EquipoPorCantidadServicio : IEquipoPorCantidadServicio{
        private IEquipoPorCantidadRepositorio repositorio;
        public EquipoPorCantidadServicio(){
        repositorio = new EquipoPorCantidadRepositorio();
        }
        public void Registrar(EquipoPorCantidad equipo){
        ValidarEquipo(equipo);
        repositorio.Agregar(equipo);
        }
        public void Modificar(EquipoPorCantidad equipo){
        if (equipo == null || equipo.IdEquipamiento <= 0) throw new ReglaNegocioException("El equipo por cantidad no es válido.");
        ValidarEquipo(equipo);
        repositorio.Modificar(equipo);
        }

        public EquipoPorCantidad ObtenerPorId(int id){
        if (id <= 0) throw new ReglaNegocioException("El identificador no es válido."); 
        return repositorio.ObtenerPorId(id);
        }
        private void ValidarEquipo(EquipoPorCantidad equipo){
        if (equipo == null) throw new ReglaNegocioException("El equipo es obligatorio.");
        if (equipo.IdEquipamiento <= 0) throw new ReglaNegocioException("Debe existir un equipamiento asociado.");
        if (equipo.CantidadTotal < 0) throw new ReglaNegocioException("La cantidad total no puede ser negativa.");
       }
    }
}
