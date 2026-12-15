using Entidades;

namespace AccesoDatos
{
    public interface IEquipoPorCantidadRepositorio
    {
        void Agregar(EquipoPorCantidad equipo);
        void Modificar(EquipoPorCantidad equipo);
        EquipoPorCantidad ObtenerPorId(int id);
    }
}
