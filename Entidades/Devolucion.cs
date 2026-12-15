using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Devolucion
    {
        public int IdDevolucion { get; set; }
        public DateTime FechaHora { get; set; }
        public string EstadoGeneral { get; set; }
        public string Observaciones { get; set; }
        public int IdContratacion { get; set; }
    }
}
