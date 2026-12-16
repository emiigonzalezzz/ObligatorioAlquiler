using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class CargoAdicional{
        public int IdCargo { get; set; }
        public string Concepto { get; set; }
        public decimal Importe { get; set; }
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
        public int IdContratacion { get; set; }
    }
}
