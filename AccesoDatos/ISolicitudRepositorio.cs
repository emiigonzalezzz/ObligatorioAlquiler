using Entidades;

namespace AccesoDatos
{
    public interface ISolicitudRepositorio
    {
        List<Solicitud> ObtenerTodos();
        void Agregar(Solicitud solicitud);
        void CambiarEstado(int idSolicitud, string estado);
    }
}

