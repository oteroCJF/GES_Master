namespace DGSG.Web.Models.Graficas
{
    public class ResultadoGraficaAdministrador
    {
        public int cantCargados { get; set; }
        public int cantFirmados { get; set; }
        public int cantCambioSIM { get; set; }
        public int MDM { get; set; }
        public ChartPie pieGeneral { get; set; }
        public ChartPie pieSim { get; set; }
        public ChartPie pieMdm { get; set; }
        public ChartLine lineFirmados { get; set; }
        public dynamic puestos { get; set; }
        public dynamic marcaModelo { get; set; }
        public ChartBar barInmuebles { get; set; }
    }
}
