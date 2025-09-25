using System;

namespace DGSG.Core.ViewModel.Plantilla
{
    public class PlantillaInfo
    {
        public int exp { get; set; }
        public string nombre { get; set; }
        public string paterno { get; set; }
        public string materno { get; set; }
        public string rfc { get; set; }
        public string nom_puesto { get; set; }
        public string adscripcion { get; set; }
        public int num_plaza { get; set; }
        public DateTime fech_ini_nomb { get; set; }
        public DateTime fech_fin_nomb { get; set; }
        public string tpo_nomb { get; set; }
        public string SatusEmp { get; set; }
        public DateTime fech_baja { get; set; }
        public DateTime InicioLic_Susp { get; set; }
        public DateTime FinLic_Susp { get; set; }
        public string Observ { get; set; }
    }
}