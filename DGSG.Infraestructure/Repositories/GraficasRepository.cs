using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Graficas;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public class GraficasRepository : IGraficasRepository
    {
        private readonly HerramientasContext context;

        public GraficasRepository(HerramientasContext context)
        {
            this.context = context;
        }

        public IEnumerable<GraficaTotalDirector> TotalesDirector(string dominio)
        {
            return context.GraficaTotalDirector
                        .FromSql("exec uspResguardoDirectorResponsableInmuebleTotales {0}", dominio)
                        .ToList();
        }
    }
}
