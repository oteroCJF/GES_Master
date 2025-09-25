using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGSG.Core.ViewModel.ResguardoTelefonia
{
    public class Resguardo
    {
        public Resguardo()
        {
            
        }
        [Key]
        public int Id { get; set; }
        public int FkPerfil { get; set; }
        public string Perfil { get; set; }
        public string Clave { get; set; }
        public string NombreInmueble { get; set; }
        public string DireccionInmueble { get; set; }
        public string Puesto { get; set; }
        public string NumeroExpediente { get; set; }
        public string NombreCompleto { get; set; }
        public string Adscripcion { get; set; }
        public string IMEI { get; set; }
        public string SIM { get; set; }
        public string NumeroDeLinea { get; set; }
        public bool? Implementacion { get; set; }
        public bool MDM { get; set; }
        public bool CambioSIM { get; set; }
        public DateTime? FechaResguardo { get; set; }
        public string GuidValidacion { get; set; }
        public string Archivo { get; set; }
        public string ArchivoBaja { get; set; }
        [ForeignKey(nameof(Resguardo.Id))]
        public IEnumerable<Accesorio> Accesorios { get; set; }

        //información de baja
        public DateTime? FechaBaja { get; set; }
        public string GuidBaja { get; set; }
        public int? idBaja { get; set; }
        public string motivoBaja { get; set; }
    }
}
