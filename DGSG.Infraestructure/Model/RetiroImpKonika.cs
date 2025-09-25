using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class RetiroImpKonika
    {
        public int pkRetiroImpKonika { get; set; }
        public int? fnIdKonika { get; set; }
        public string fcTipo { get; set; }
        public string fcModelo { get; set; }
        public string fcSerie { get; set; }
        public string fcInmueble { get; set; }
        public string fcDomicilio { get; set; }
        public string fcColonia { get; set; }
        public string fcCodigoPostal { get; set; }
        public string fcCiudad { get; set; }
        public string fcEstado { get; set; }
        public string fcObservaciones { get; set; }
        public DateTime? fdCargado { get; set; }
        public DateTime? fdResguardo { get; set; }
        public DateTime? fdLiberacionEquipo { get; set; }
        public string fcUsuarioLiberacion { get; set; }
        public string fcGuidValidacion { get; set; }
        public string fcUsuario { get; set; }
        public bool? flContadores { get; set; }
        public bool? flBorrado { get; set; }
        public bool? flRetiroPapel { get; set; }
        public bool? flRetiroCableDatos { get; set; }
        public string fcEdificio { get; set; }
    }
}
