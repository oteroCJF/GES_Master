using System;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class ConsultaReporteSharp
    {
        public int Id { get; set; }
        public string Estatus { get; set; }
        public string Folio { get; set; }
        public string Marca { get; set; }
        public string IP { get; set; }
        public int? Contador { get; set; }
        public string Detalle { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string UbicacionDetalle { get; set; }
        public DateTime? FechaAsignacion { get; set; }
        public string IDInmueble { get; set; }
        public string Organo { get; set; }
        public string Inmueble { get; set; }
        public string Domicilio { get; set; }
        public string Telefono { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string ConctactoCJF { get; set; }
        public string CargoCJF { get; set; }
        public string ContactoEmail { get; set; }
        public DateTime? RegistroResguardo { get; set; }
        public string UsuarioRegistroResguardo { get; set; }
        public string Observaciones { get; set; }
        public DateTime? AltaEquipo { get; set; }
        public int? ContadorInicial { get; set; }
    }
}
