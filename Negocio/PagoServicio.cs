using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public class PagoServicio : IPagoServicio{
        private IPagoRepositorio repositorio;
        private IDetalleContratacionServicio servicioDetalle;
        public PagoServicio(){
            repositorio = new PagoRepositorio();
            servicioDetalle = new DetalleContratacionServicio();
        }
        public List<Pago> Listar()
        {
            return repositorio.ObtenerTodos();
        }
        public void Agregar(Pago pago){
            if (pago == null)throw new ReglaNegocioException("El pago es obligatorio.");
            if (pago.Importe <= 0)throw new ReglaNegocioException("El importe debe ser mayor que cero.");
            if (pago.IdContratacion <= 0)throw new ReglaNegocioException("Debe seleccionar una contratación.");
            if (pago.FechaPago > DateTime.Today)throw new ReglaNegocioException("La fecha de pago no puede ser futura.");
            List<DetalleContratacion> detalles = servicioDetalle.ListarPorContratacion(pago.IdContratacion);
            decimal importeContratado = 0;
            foreach (DetalleContratacion detalle in detalles){
                importeContratado += detalle.CantidadContratada * detalle.PrecioUnitarioAcordado;
            }
            decimal pagosRegistrados = 0;
            foreach (Pago pagoExistente in repositorio.ObtenerTodos()){
                if (pagoExistente.IdContratacion == pago.IdContratacion){
                    pagosRegistrados += pagoExistente.Importe;
                }
            }
            decimal saldoPendiente = importeContratado - pagosRegistrados;
            if (pago.Importe > saldoPendiente) throw new ReglaNegocioException("El importe del pago supera el saldo pendiente de la contratación.");
            repositorio.Agregar(pago);
        }
    }
}
