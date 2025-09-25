using System;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class PieTotalesFacturas
    {
        public string Opcion { get; set; }
        public int Total { get; set; }
    }

    public class ServicioPorMesValidacion
    {
        public string Servicio { get; set; }
        public int Anio { get; set; }
        public string Mes { get; set; }
        public int NoInfoAdminFactura { get; set; }
        public int ValidadoAdminFactura { get; set; }
        public int RechazadoAdminFactura { get; set; }
        public int NoRepoAdminFactura { get; set; }
        public int TramitadoDG { get; set; }
        public int PagadoDG { get; set; }
        public int RechazadoDG { get; set; }
        public int Total { get; set; }
        public DateTime Fecha { get; set; }
    }
}