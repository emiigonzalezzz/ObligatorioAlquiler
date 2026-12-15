using Entidades;

namespace AccesoDatos
{
    public interface IContratacionRepositorio
    {
        List<Contratacion> ObtenerTodos();
        void Agregar(Contratacion contratacion);
        void AceptarSolicitud(Contratacion contratacion);
        void AceptarSolicitudCompleta(
        Contratacion contratacion,
        List<DetalleContratacion> detalles,
        List<ReservaEquipo> reservas);
        void Cancelar(Contratacion contratacion);
    }
}
