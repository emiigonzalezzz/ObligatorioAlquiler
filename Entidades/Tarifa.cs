using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Tarifa{
        public int IdTarifa { get; set; }
        public decimal Precio { get; set; }
        public string Modalidad { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int IdTipoEquipamiento { get; set; }
    }
}
