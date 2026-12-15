using Entidades;

namespace AccesoDatos
{
    public interface IDetalleContratacionRepositorio
    {
        List<DetalleContratacion> ObtenerPorContratacion(int idContratacion);
        void Agregar(DetalleContratacion detalle);
    }
}
