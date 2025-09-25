namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InventarioSharpReubicarPost
    {
        public InventarioSharpReubicarPost()
        {

        }
        public int FkInventario { get; set; }
        public int IdInmueble { get; set; }
        public string Estado { get; set; }
        public int IdCiudad { get; set; }
        public int Circuito { get; set; }
        public string Organo { get; set; }
        public string Reporte { get; set; }
    }
}