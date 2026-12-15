using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class DetalleDevolucion{
        public int IdDetalleDevolucion { get; set; }
        public string EstadoRecibido { get; set; }
        public string DañoDetectado { get; set; }
        public int Faltante { get; set; }
        public string Observaciones { get; set; }
        public int IdDevolucion { get; set; }
        public int IdEquipamiento { get; set; }
        public int CantidadRecibida { get; set; }
    }
}
