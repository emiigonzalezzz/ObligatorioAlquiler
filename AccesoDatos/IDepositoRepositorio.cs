using Entidades;

namespace AccesoDatos
{
    public interface IDepositoRepositorio
    {
        int Agregar(Deposito deposito);
        void Modificar(Deposito deposito);
        Deposito ObtenerPorId(int id);
        List<Deposito> ObtenerTodos();
    }
}
