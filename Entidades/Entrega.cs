using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Entrega{
        public int IdEntrega { get; set; }
        public DateTime FechaHora { get; set; }
        public string Modalidad { get; set; }
        public string Lugar { get; set; }
        public int IdContratacion { get; set; }
    }
}
