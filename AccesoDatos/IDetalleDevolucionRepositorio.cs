using Entidades;
namespace AccesoDatos
{
    public interface IDetalleDevolucionRepositorio
    {
        List<DetalleDevolucion> ObtenerTodos();
        void Agregar(DetalleDevolucion detalle);
    }
}
