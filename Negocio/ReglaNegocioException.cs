using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio
{
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje)
            : base(mensaje)
        {
        }
    }
}
