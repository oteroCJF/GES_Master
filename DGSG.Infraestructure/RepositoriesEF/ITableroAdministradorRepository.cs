using System.Dynamic;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface ITableroAdministradorRepository
    {
        ExpandoObject TableroAdministradorResguardos(int proyecto);
    }
}