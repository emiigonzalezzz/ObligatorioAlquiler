using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Equipamiento{
        public int IdEquipamiento { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public int IdTipoEquipamiento { get; set; }
        public int IdDeposito { get; set; }
        public EquipoIndividualizable Individualizable { get; set; }
        public EquipoPorCantidad PorCantidad { get; set; }
    }
}
