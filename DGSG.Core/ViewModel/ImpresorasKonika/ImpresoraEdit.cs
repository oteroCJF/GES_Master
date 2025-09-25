using System.Collections.Generic;

namespace DGSG.Core.ViewModel.ImpresorasKonika
{
    public class ImpresoraEdit
    {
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
        public List<string> ListaEstados { get; set; }
    }
}
