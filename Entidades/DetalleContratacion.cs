using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class DetalleContratacion{
        public int IdDetalleContratacion { get; set; }
        public int CantidadContratada { get; set; }
        public decimal PrecioUnitarioAcordado { get; set; }
        public int IdContratacion { get; set; }
        public int IdEquipamiento { get; set; }
        public int IdTarifa { get; set; }
    }
}
