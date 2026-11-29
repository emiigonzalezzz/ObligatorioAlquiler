using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class EquipoIndividualizableServicio : IEquipoIndividualizableServicio{
        private IEquipoIndividualizableRepositorio repositorio;
        public EquipoIndividualizableServicio(){
        repositorio = new EquipoIndividualizableRepositorio();
        }
        public void Registrar(EquipoIndividualizable equipo){
        ValidarEquipo(equipo);
        repositorio.Agregar(equipo);
        }
        public void Modificar(EquipoIndividualizable equipo){
        if (equipo == null || equipo.IdEquipamiento <= 0) throw new ReglaNegocioException("El equipo individualizable no es válido.");
        ValidarEquipo(equipo);
        repositorio.Modificar(equipo);
        }
        public EquipoIndividualizable ObtenerPorId(int id){
        if (id <= 0) throw new ReglaNegocioException("El identificador no es válido.");
        return repositorio.ObtenerPorId(id);
        }
        private void ValidarEquipo(EquipoIndividualizable equipo){
            if (equipo == null) throw new ReglaNegocioException("El equipo es obligatorio.");
            if (equipo.IdEquipamiento <= 0) throw new ReglaNegocioException("Debe existir un equipamiento asociado.");
            if (string.IsNullOrWhiteSpace(equipo.NumeroSerie)) throw new ReglaNegocioException("Debe ingresar el número de serie.");
            if (equipo.NumeroSerie.Length > 50) throw new ReglaNegocioException("El número de serie no puede superar los 50 caracteres.");
            if (equipo.Modelo != null && equipo.Modelo.Length > 100) throw new ReglaNegocioException("El modelo no puede superar los 100 caracteres.");
            if (equipo.Marca != null && equipo.Marca.Length > 100) throw new ReglaNegocioException("La marca no puede superar los 100 caracteres.");
        }
    }
}
