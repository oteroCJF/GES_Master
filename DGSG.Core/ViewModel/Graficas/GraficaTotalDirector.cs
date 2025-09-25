using System.ComponentModel.DataAnnotations;

namespace DGSG.Core.ViewModel.Graficas
{
    public class GraficaTotalDirector
    {
        [Key]
        public string Clave { get; set; }
        public string Nombre { get; set; }
        public int Total { get; set; }
        public int Pendiente { get; set; }
    }
}
