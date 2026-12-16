using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IDevolucionServicio{
        List<Devolucion> Listar();
        void Agregar(Devolucion devolucion);
        void AgregarCompleta(Devolucion devolucion, List<DetalleDevolucion> detalles, List<CargoAdicional> cargos);
    }
}
