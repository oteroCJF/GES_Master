using DGSG.Infraestructure.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IComedorRepository
    {
        IQueryable<ConsumoComedor> ObtenerCombos();
    }

    public class ComedorRepository : IComedorRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public ComedorRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public IQueryable<ConsumoComedor> ObtenerCombos()
        {
            return context.ConsumoComedor.Select(a => a);
        }
    }
}
