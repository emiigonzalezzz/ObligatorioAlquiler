using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Mantenimiento{
        public int IdMantenimiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; }
        public string TipoMantenimiento { get; set; }
        public string Resultado { get; set; }
        public decimal Costo { get; set; }
        public int IdEquipamiento { get; set; }
    }
}
