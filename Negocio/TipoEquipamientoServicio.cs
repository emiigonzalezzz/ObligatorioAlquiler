using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio
{
    public class TipoEquipamientoServicio : ITipoEquipamientoServicio{
        private ITipoEquipamientoRepositorio repositorio;
        public TipoEquipamientoServicio(){
            repositorio = new TipoEquipamientoRepositorio();
        }
        public int Registrar(TipoEquipamiento tipo){
            ValidarTipo(tipo);
            return repositorio.Agregar(tipo);
        }
        public void Modificar(TipoEquipamiento tipo){
            if (tipo == null || tipo.IdTipoEquipamiento <= 0)
                throw new ReglaNegocioException("El tipo de equipamiento no es válido.");
            ValidarTipo(tipo);
            repositorio.Modificar(tipo);
        }
        public TipoEquipamiento ObtenerPorId(int id){
            if (id <= 0)
                throw new ReglaNegocioException("El identificador no es válido.");
            return repositorio.ObtenerPorId(id);
        }
        public List<TipoEquipamiento> Listar()
        {
            return repositorio.ObtenerTodos();
        }
        private void ValidarTipo(TipoEquipamiento tipo){
            if (tipo == null) throw new ReglaNegocioException("El tipo de equipamiento es obligatorio.");
            if (string.IsNullOrWhiteSpace(tipo.Nombre)) throw new ReglaNegocioException("Debe ingresar el nombre.");
            if (tipo.Nombre.Length > 100) throw new ReglaNegocioException("El nombre no puede superar los 100 caracteres.");
            if (tipo.Descripcion != null && tipo.Descripcion.Length > 500) throw new ReglaNegocioException("La descripción no puede superar los 500 caracteres.");
        }
    }
}
