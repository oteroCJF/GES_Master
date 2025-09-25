using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class InventarioSHARP
    {
        public int pkImpresora { get; set; }
        public string fcStatus { get; set; }
        public string fcFolio { get; set; }
        public string fcMcanufacturer { get; set; }
        public string fcIPAddress { get; set; }
        public int? fiContador { get; set; }
        public string fcDetalle { get; set; }
        public string fcModeloImpresora { get; set; }
        public string fcSerieImpresora { get; set; }
        public string fcDescrpcionAccesorio1 { get; set; }
        public string fcModeloAccesorio1 { get; set; }
        public string fcSerieAccesorio1 { get; set; }
        public string fcDescrpcionAccesorio2 { get; set; }
        public string fcModeloAccesorio2 { get; set; }
        public string fcSerieAccesorio2 { get; set; }
        public string fcDescrpcionAccesorio3 { get; set; }
        public string fcModeloAccesorio3 { get; set; }
        public string fcSerieAccesorio3 { get; set; }
        public string fcDescrpcionAccesorio4 { get; set; }
        public string fcModeloAccesorio4 { get; set; }
        public string fcSerieAccesorio4 { get; set; }
        public string fcUbicacionDetalle { get; set; }
        public DateTime? dtFechaAsignacion { get; set; }
        public string fcIDInmueble { get; set; }
        public string fcOrgano { get; set; }
        public string fcInmueble { get; set; }
        public string fcDomicilio { get; set; }
        public string fcTelefono { get; set; }
        public string fcCiudad { get; set; }
        public string fcEstado { get; set; }
        public string fcContactoCJF { get; set; }
        public string fcCargoCJF { get; set; }
        public string fcContactoEmailCJF { get; set; }
        public string fcExpedienteCJF { get; set; }
        public string fcResguardanteCJF { get; set; }
        public bool? fiResguardoSharpCorrecto { get; set; }
        public DateTime? fdRegistroResguardo { get; set; }
        public string fcUsuarioRegistroResguardo { get; set; }
        public string fcObservaciones { get; set; }
        public string fcArchivoGuid { get; set; }
        public string fcArchivoNombreOrig { get; set; }
        public DateTime? fdAltaEquipo { get; set; }
        public int? fnContadorInicial { get; set; }
        public string fcReporte { get; set; }
        public DateTime? fdRegistroInventario { get; set; }
        public string fcUsuarioRegistroInventario { get; set; }
        public DateTime? fdBaja { get; set; }
        public string fcUsuarioBaja { get; set; }
    }
}
