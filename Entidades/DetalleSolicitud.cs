using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class DetalleSolicitud{
        public int IdDetalle { get; set; }
        public int CantidadSolicitada { get; set; }
        public string Observaciones { get; set; }
        public int IdSolicitud { get; set; }
        public int IdTipoEquipamiento { get; set; }
    }
}
