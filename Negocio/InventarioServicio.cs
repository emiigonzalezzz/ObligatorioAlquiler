using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class InventarioServicio : IInventarioServicio{
        private IInventarioRepositorio repositorio;
        public InventarioServicio(){
            repositorio = new InventarioRepositorio();
        }
        public List<Inventario> Listar(int? idDeposito, int? idTipo){
            return repositorio.ObtenerTodos(idDeposito, idTipo);
        }
        public void CambiarEstado(int idEquipamiento, string estado){
            if (idEquipamiento <= 0) throw new ReglaNegocioException("El equipamiento no es válido.");
            if (string.IsNullOrWhiteSpace(estado)) throw new ReglaNegocioException("Debe seleccionar un estado.");
            string[] estadosPermitidos ={
                "Disponible",
                "Reservado",
                "En preparación",
                "Alquilado",
                "En mantenimiento",
                "Fuera de servicio"
            };
            if (System.Array.IndexOf(estadosPermitidos, estado) == -1) throw new ReglaNegocioException("El estado seleccionado no es válido.");
            repositorio.CambiarEstado(idEquipamiento, estado);
      }
  }
}
