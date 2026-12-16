using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class ReporteCuentasPorCobrar{
        public int IdContratacion { get; set; }
        public string Cliente { get; set; }
        public decimal ImporteTotalContratado { get; set; }
        public decimal PagosRegistrados { get; set; }
        public decimal SaldoPendiente { get; set; }
    }
}
