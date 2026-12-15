using Entidades;

namespace AccesoDatos
{
    public interface IDetalleSolicitudRepositorio
    {
        List<DetalleSolicitud> ObtenerPorSolicitud(int idSolicitud);
        void Agregar(DetalleSolicitud detalle);
    }
}
