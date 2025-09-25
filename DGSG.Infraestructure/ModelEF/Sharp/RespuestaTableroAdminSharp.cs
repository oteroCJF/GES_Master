using System.Collections.Generic;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class RespuestaTableroAdminSharp
    {
        public RespuestaTableroAdminSharp()
        {
        }
        public int TotalRegistro { get; set; }
        public List<MarcaModeloSharp> ListaMarcas { get; set; }
        public List<CircuitoDatos> ListaCircuito { get; set; }
       
    }

    public class MarcaModeloSharp
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Total { get; set; }
    }
    public class CircuitoDatos
    {
        public string Estado { get; set; }
        public int Total { get; set; }
        public int ConDocumento { get; set; }
    }
}