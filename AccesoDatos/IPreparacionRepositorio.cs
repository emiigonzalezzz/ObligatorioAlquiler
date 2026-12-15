using Entidades;

namespace AccesoDatos
{
    public interface IPreparacionRepositorio
    {
        List<Preparacion> ObtenerTodos();
        void Agregar(Preparacion preparacion);
    }
}
