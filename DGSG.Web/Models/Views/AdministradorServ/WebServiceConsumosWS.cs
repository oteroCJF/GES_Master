using System;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class WebServiceConsumosWS
    {
        public int fiEjercicioConsumo { get; set; }
        public int fiIdConsumo { get; set; }
        public int fiExpSP { get; set; }
        public string Nombre { get; set; }
        public DateTime fdFchConsumo { get; set; }
        public string fcComedor { get; set; }
        public string fcEstatus { get; set; }
        public int fiIdEstatus { get; set; }
        public int fiIdComedor { get; set; }
    }
}