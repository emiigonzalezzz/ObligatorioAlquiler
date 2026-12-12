using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class EquipamientoServicio : IEquipamientoServicio{
        private IEquipamientoRepositorio repositorio;
        public EquipamientoServicio(){
        repositorio = new EquipamientoRepositorio();
        }
        public int Registrar(Equipamiento equipo){
        ValidarEquipo(equipo);
        return repositorio.Agregar(equipo);
        }
        public int RegistrarCompleto(Equipamiento equipo,EquipoIndividualizable individualizable,EquipoPorCantidad porCantidad){
            ValidarEquipo(equipo);
            if (individualizable == null && porCantidad == null)
            throw new ReglaNegocioException("Debe seleccionar el tipo de equipo.");
            if (individualizable != null && porCantidad != null)
            throw new ReglaNegocioException("Seleccione un solo tipo de equipo.");
            EquipamientoRepositorio repo = new EquipamientoRepositorio();
            return repo.AgregarCompleto(equipo,individualizable,porCantidad);
        }
        public void Modificar(Equipamiento equipo){
            if (equipo == null || equipo.IdEquipamiento <= 0) throw new ReglaNegocioException("El equipamiento no es válido.");
            ValidarEquipo(equipo);
            repositorio.Modificar(equipo);
        }
        public void ModificarCompleto(
        Equipamiento equipo,
        EquipoIndividualizable individualizable,
        EquipoPorCantidad porCantidad){
        if (equipo == null || equipo.IdEquipamiento <= 0)
            throw new ReglaNegocioException("El equipamiento no es válido.");
            ValidarEquipo(equipo);
            if (individualizable == null && porCantidad == null)
                throw new ReglaNegocioException("Debe seleccionar el tipo de equipo.");
            if (individualizable != null && porCantidad != null)
                throw new ReglaNegocioException("Seleccione un solo tipo de equipo.");
            repositorio.ModificarCompleto(equipo, individualizable, porCantidad);
        }
        public Equipamiento ObtenerPorId(int id){
        if (id <= 0) throw new ReglaNegocioException("El identificador no es válido.");
        return repositorio.ObtenerPorId(id);
        }
        public List<Equipamiento> Listar(){
        return repositorio.ObtenerTodos();
        }
        private void ValidarEquipo(Equipamiento equipo){
        if (equipo == null) throw new ReglaNegocioException("El equipamiento es obligatorio.");
        if (string.IsNullOrWhiteSpace(equipo.Nombre)) throw new ReglaNegocioException("Debe ingresar el nombre.");
        if (equipo.Nombre.Length > 100) throw new ReglaNegocioException("El nombre no puede superar los 100 caracteres.");
        if (equipo.Descripcion != null && equipo.Descripcion.Length > 500) throw new ReglaNegocioException("La descripción no puede superar los 500 caracteres.");
        if (string.IsNullOrWhiteSpace(equipo.Estado)) throw new ReglaNegocioException("Debe seleccionar un estado.");
        string[] estadosPermitidos ={"Disponible","Reservado","En preparación","Alquilado","En mantenimiento","Fuera de servicio"
            };
        if (Array.IndexOf(estadosPermitidos, equipo.Estado) == -1) throw new ReglaNegocioException("El estado seleccionado no es válido.");
        if (equipo.IdTipoEquipamiento <= 0) throw new ReglaNegocioException("Debe seleccionar un tipo de equipamiento.");
        if (equipo.IdDeposito <= 0) throw new ReglaNegocioException("Debe seleccionar un depósito.");
        }
    }
}
