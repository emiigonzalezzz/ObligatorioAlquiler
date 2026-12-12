using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Solicitud{
        public int IdSolicitud { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string EstadoSolicitud { get; set; }
        public string Observaciones { get; set; }
        public int IdCliente { get; set; }
    }
}
