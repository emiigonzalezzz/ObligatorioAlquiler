using Entidades;

namespace AccesoDatos
{
    public interface ITipoEquipamientoRepositorio
    {
        int Agregar(TipoEquipamiento tipo);
        void Modificar(TipoEquipamiento tipo);
        TipoEquipamiento ObtenerPorId(int id);
        List<TipoEquipamiento> ObtenerTodos();
    }
}
