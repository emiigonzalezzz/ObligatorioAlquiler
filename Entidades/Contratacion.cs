using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Contratacion{
        public int IdContratacion { get; set; }
        public DateTime FechaContratacion { get; set; }
        public string EstadoContratacion { get; set; }
        public DateTime FechaInicioAlquiler { get; set; }
        public DateTime FechaFinAlquiler { get; set; }
        public int IdSolicitud { get; set; }
    }
}
