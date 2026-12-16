using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Pago{
        public int IdPago { get; set; }
        public decimal Importe { get; set; }
        public DateTime FechaPago { get; set; }
        public int IdContratacion { get; set; }
    }
}
