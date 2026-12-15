using Entidades;

namespace AccesoDatos
{
    public interface IInventarioRepositorio
    {
        List<Inventario> ObtenerTodos(int? idDeposito, int? idTipo);
        void CambiarEstado(int idEquipamiento, string estado);
    }
}
