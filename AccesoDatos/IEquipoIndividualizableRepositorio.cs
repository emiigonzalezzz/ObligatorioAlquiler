using Entidades;

namespace AccesoDatos
{
    public interface IEquipoIndividualizableRepositorio
    {
        void Agregar(EquipoIndividualizable equipo);
        void Modificar(EquipoIndividualizable equipo);
        EquipoIndividualizable ObtenerPorId(int id);
    }
}
