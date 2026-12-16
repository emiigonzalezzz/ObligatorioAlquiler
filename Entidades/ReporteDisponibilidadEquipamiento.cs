using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades {
    public class ReporteDisponibilidadEquipamiento{
        public string Deposito { get; set; }
        public string TipoEquipamiento { get; set; }
        public int CantidadTotal { get; set; }
        public int CantidadComprometida { get; set; }
        public int CantidadDisponible { get; set; }
    }
}
