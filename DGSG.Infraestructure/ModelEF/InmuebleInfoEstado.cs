namespace DGSG.Infraestructure.ModelEF
{
    public class InmuebleInfoEstado
    {
        public int pkInmueble { get; set; }
        public string Clave { get; set; }
        public string Estado { get; set; }
        public int Circuito { get; set; }
        public string Nombre { get; set; }
        public string Localidad { get; set; }
        public string Titular { get; set; }
    }
}