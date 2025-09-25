using DGSG.Infraestructure.ModelEF;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IDirectorRepository
    {
        IQueryable<ResgTelInventarioDirector> GetInventarioDirector(string nombreDA);
        bool DirectorResguardoPertenece(string nombreDA, int id);
        List<DirectorInmueble> DirectorInmublesRelacionados(string dominio);
        int Pertenece(string idInmuelble);
    }
}