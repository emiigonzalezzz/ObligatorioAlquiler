using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Preparacion{
        public int IdPreparacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public int IdContratacion { get; set; }
    }
}
