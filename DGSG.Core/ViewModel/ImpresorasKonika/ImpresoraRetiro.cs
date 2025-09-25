using System;

namespace DGSG.Core.ViewModel.ImpresorasKonika
{
    public class ImpresoraRetiro
    {
        public ImpresoraRetiro()
        {

        }
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string Inmueble { get; set; }
        public string Domicilio { get; set; }
        public string Colonia { get; set; }
        public string CodigoPostal { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaCargado { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public string GuidValidacion { get; set; }
        public string Usuario { get; set; }
        public string DocBajaOperativa { get; set; }
        public DateTime? FechaDocBajaOperativa { get; set; }
        public DateTime? FechaLiberacionEquipo { get; set; }
        public string UsuarioRetiro { get; set; }
        public bool Contadores { get; set; }
        public bool Borrado { get; set; }
        public bool RetiroPapel { get; set; }
        public bool RetiroCableDatos { get; set; }
        //Documentos generales de konica, contadores ,etc
        public string ArchivoGeneralKonika { get; set; }
        public DateTime? FechaArchivoGeneralKonika { get; set; }
        public string Observaciones { get; set; }
    }
}