using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class ReservaEquipo{
        public int IdReserva { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public string EstadoReserva { get; set; }
        public int IdEquipamiento { get; set; }
        public int IdContratacion { get; set; }
        public int IdEquipamientoContratado { get; set; }
    }
}
