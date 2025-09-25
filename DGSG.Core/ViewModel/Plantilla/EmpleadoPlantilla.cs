using System;
using System.ComponentModel.DataAnnotations;

namespace DGSG.Core.ViewModel.Plantilla
{
    public class EmpleadoPlantilla
    {
        [Key]
        public int exp { get; set; }
        public string nombre { get; set; }
        public string paterno { get; set; }
        public string materno { get; set; }
        public string rfc { get; set; }
        public string nom_puesto { get; set; }
        public string adscripcion { get; set; }
        public int num_plaza { get; set; }
        public string fech_ini_nomb { get; set; }
        public string fech_fin_nomb { get; set; }
        public string tpo_nomb { get; set; }
        public string SatusEmp { get; set; }
        public string fech_baja { get; set; }
        public string Inicio_lic_sup { get; set; }
        public string Fin_lic_susp { get; set; }
        public string Observ { get; set; }
    }
}
