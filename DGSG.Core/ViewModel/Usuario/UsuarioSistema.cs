using System.ComponentModel.DataAnnotations;

namespace DGSG.Core.ViewModel.Usuario
{
    public class UsuarioSistema
    {
        public UsuarioSistema()
        {

        }
        [Key]
        public int Usuario { get; set; }
        public int Director { get; set; }
        public int Administrador { get; set; }
        public int AdministradorServ { get; set; }
        public int AdministradorSharp { get; set; }
    }
}
