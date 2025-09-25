using System.Collections.Generic;
using DGSG.Core.ViewModel.Graficas;

namespace DGSG.Core.Interfaces.Repositories
{
    public interface IGraficasRepository
    {
        IEnumerable<GraficaTotalDirector> TotalesDirector(string dominio);
    }
}