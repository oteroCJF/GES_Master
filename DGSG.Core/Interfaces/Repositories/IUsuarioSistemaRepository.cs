using DGSG.Core.ViewModel.Usuario;

namespace DGSG.Core.Interfaces.Repositories
{
    public interface IUsuarioSistemaRepository
    {
        UsuarioSistema GetUsuarioSistema(string dominio);
    }
}