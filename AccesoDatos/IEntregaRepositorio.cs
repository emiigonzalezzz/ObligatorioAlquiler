using Entidades;

namespace AccesoDatos
{
    public interface IEntregaRepositorio
    {
        List<Entrega> ObtenerTodos();
        void Agregar(Entrega entrega);
    }
}
