using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class MantenimientoServicio : IMantenimientoServicio{
        private IMantenimientoRepositorio repositorio =new MantenimientoRepositorio();
        public List<Mantenimiento> Listar(){
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Mantenimiento mantenimiento){
            if (mantenimiento == null) throw new Exception("El mantenimiento es obligatorio.");
            if (mantenimiento.IdEquipamiento <= 0) throw new Exception("Debe seleccionar un equipamiento.");
            if (string.IsNullOrWhiteSpace(mantenimiento.Motivo)) throw new Exception("Debe ingresar el motivo.");
            if (string.IsNullOrWhiteSpace(mantenimiento.TipoMantenimiento)) throw new Exception("Debe indicar el tipo de mantenimiento.");
            if (mantenimiento.Costo < 0) throw new Exception("El costo no puede ser negativo.");
            repositorio.Agregar(mantenimiento);
        }
        public void Finalizar(int idMantenimiento, string resultado, int idEquipamiento, string estadoFinal){
            if (idMantenimiento <= 0)throw new Exception("Debe seleccionar un mantenimiento.");
            if (string.IsNullOrWhiteSpace(resultado))throw new Exception("Debe ingresar el resultado del mantenimiento.");
            if (idEquipamiento <= 0)throw new Exception("El equipamiento no es válido.");
            if (estadoFinal != "Disponible" && estadoFinal != "Fuera de servicio")throw new Exception("Debe seleccionar un estado final válido.");
            repositorio.ActualizarResultado(idMantenimiento, resultado);
            InventarioServicio inventarioServicio = new InventarioServicio();
            inventarioServicio.CambiarEstado(idEquipamiento, estadoFinal);
        }
    }
}
