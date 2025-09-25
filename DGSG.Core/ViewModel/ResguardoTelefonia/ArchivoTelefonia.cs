using System.ComponentModel.DataAnnotations;

namespace DGSG.Core.ViewModel.ResguardoTelefonia
{
    public class ArchivoTelefonia
    {
        [Key]
        public int Id { get; set; }
        public string Guid { get; set; }
        public string NombreOriginal { get; set; }
    }
}