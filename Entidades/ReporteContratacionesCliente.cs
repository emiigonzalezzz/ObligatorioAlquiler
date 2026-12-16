using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class ReporteContratacionesCliente{
        public string Cliente { get; set; }
        public int CantidadContrataciones { get; set; }
        public decimal ImporteTotalContratado { get; set; }
    }
}
