using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Usuario;
using DGSG.Web.Controllers.api;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DGSG.Web.Seguridad
{
    public class MyClaimsTransformer: IClaimsTransformation
    {
        private readonly IUsuarioSistemaRepository repository;

        //private readonly IUnitOfWorkSecurity _unitOfWork;

        // Can consume services from DI as needed, including scoped DbContexts
        public MyClaimsTransformer(IUsuarioSistemaRepository repository)
        {
            this.repository = repository;
        }
        
        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            if (principal.Identity.IsAuthenticated)
            {
                UsuarioSistema usuarioSistema = repository.GetUsuarioSistema(Utilerias.UsuarioDominio(principal.Identity.Name));
                
                
                // get this from cache or db
                //options.AddPolicy("policyEmpleado", policy =>
                //   policy.RequireClaim("p1", "Empleado"));

                //options.AddPolicy("policyAdministrador", policy =>
                //   policy.RequireClaim("p2", "Administrador"));

                //options.AddPolicy("policyDirector", policy =>
                //   policy.RequireClaim("p3", "Director"));
                if (usuarioSistema.Administrador != 0)
                    (principal.Identity as ClaimsIdentity)
                       .AddClaim(new Claim("p2", "Administrador"));

                if (usuarioSistema.Director != 0)
                    (principal.Identity as ClaimsIdentity)
                       .AddClaim(new Claim("p3", "Director"));

                if (usuarioSistema.AdministradorServ != 0)
                    (principal.Identity as ClaimsIdentity)
                       .AddClaim(new Claim("p4", "AdministradorServ"));

                if (usuarioSistema.AdministradorServ != 0)
                    (principal.Identity as ClaimsIdentity)
                       .AddClaim(new Claim("p5", "AdministradorSharp"));
            }
            return await Task.FromResult(principal);
        }
    }
}
