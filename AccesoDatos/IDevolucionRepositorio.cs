using Entidades;
using System.Collections.Generic;
namespace AccesoDatos{
    public interface IDevolucionRepositorio{
        List<Devolucion> ObtenerTodos();
        void Agregar(Devolucion devolucion);
        void AgregarCompleta(Devolucion devolucion, List<DetalleDevolucion> detalles, List<CargoAdicional> cargos);
    }
}
