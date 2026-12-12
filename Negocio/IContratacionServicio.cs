using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio{
    public interface IContratacionServicio{
        List<Contratacion> Listar();
        void Agregar(Contratacion contratacion);
        void AceptarSolicitud(Contratacion contratacion);
        void Cancelar(Contratacion contratacion);
    }
}
