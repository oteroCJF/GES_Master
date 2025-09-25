using System;

namespace DGSG.Infraestructure.ModelEF
{
    public class EstadoRepRetiro
    {
        public int pkRetiroImpKonika { get; set; }
        public string fcModelo { get; set; }
        public string fcSerie { get; set; }
        public string fcInmueble { get; set; }
        public string fcEstado { get; set; }
        public DateTime FechaDocumento { get; set; }
        public DateTime fdLiberacionEquipo { get; set; }
        public DateTime FechaCargaDocumento { get; set; }
        public DateTime fdContadores { get; set; }
        public DateTime FechaRetiro { get; set; }
        public int fiRetiro { get; set; }
    }
}