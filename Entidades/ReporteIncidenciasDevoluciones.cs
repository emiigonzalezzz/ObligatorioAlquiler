using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class ReporteIncidenciasDevoluciones{
        public string Equipamiento { get; set; }
        public int CantidadDevolucionesConIncidencias { get; set; }
        public string TipoIncidencia { get; set; }
        public decimal CargosAdicionales { get; set; }
    }

}
