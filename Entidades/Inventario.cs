using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades{
    public class Inventario{
        public int IdEquipamiento { get; set; }
        public string Nombre { get; set; }
        public string TipoEquipamiento { get; set; }
        public string Deposito { get; set; }
        public string Modalidad { get; set; }
        public string NumeroSerie { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Estado { get; set; }
        public int Cantidad { get; set; }
    }
}
