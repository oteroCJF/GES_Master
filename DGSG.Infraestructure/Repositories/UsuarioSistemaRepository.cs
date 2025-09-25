using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Usuario;
using DGSG.Infraestructure.Model;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public class UsuarioSistemaRepository : IUsuarioSistemaRepository
    {
        private readonly BD_HerramientasDGSGContext herramientasDGSGContext;

        public UsuarioSistemaRepository(BD_HerramientasDGSGContext herramientasDGSGContext)
        {
            this.herramientasDGSGContext = herramientasDGSGContext;
        }

        public UsuarioSistema GetUsuarioSistema(string dominio)
        {
            UsuarioSistema usuario = new UsuarioSistema();
            var director = herramientasDGSGContext.EmpleadoDirector.Where(x => x.Dominio.Equals(dominio)).FirstOrDefault();
            var admin = herramientasDGSGContext.EmpleadoAdmin.Where(x => x.Dominio.Equals(dominio)).FirstOrDefault();
            var adminServ = herramientasDGSGContext.EmpleadoAdminServ.Where(x => x.fcDominio.Equals(dominio)).FirstOrDefault();
            var adminSharp = herramientasDGSGContext.EmpleadoAdminSharp.Where(x => x.fcDominio.Equals(dominio)).FirstOrDefault();

            usuario.Usuario = 1;
            usuario.Director = director != null ? 1 : 0;
            usuario.Administrador = admin != null ? 1 : 0;
            usuario.AdministradorServ = adminServ != null ? 1 : 0;
            usuario.AdministradorSharp = adminSharp != null ? 1 : 0;

            return usuario;
        }
    }
}