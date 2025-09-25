using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public class InmuebleRepository : IInmuebleRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public InmuebleRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public IQueryable<InmuebleInfoEstado> GetInmuebleInfoEstado(int circuito)
        {
            var query = (from inm in context.Inmueble
                         join circ in context.CTEstadoRep on inm.fiCircuito equals circ.fiCircuito
                         where circ.pkCTEstadoRep == circuito
                         select new InmuebleInfoEstado
                         {
                             pkInmueble = inm.pkInmueble,
                             Circuito = inm.fiCircuito,
                             Clave = inm.fcClave,
                             Estado = circ.fcNombre,
                             Localidad = inm.fcLocalidad,
                             Nombre = inm.fcNombre,
                             Titular = inm.fcTitular
                         });

            return query;
        }

        public IQueryable<MapPoints> getPoints()
        {
            var query = (from inm in context.Inmueble
                         select new MapPoints
                         {
                             pkInmueble=inm.pkInmueble,
                             Name = inm.fcNombre,
                             Lat=inm.fdLatitud,
                             Lon=inm.fdLongitud
                         });
            return query;
        }

        public Inmueble GetInfoInmueble(int id)
        {
            return context.Inmueble.FirstOrDefault(x => x.pkInmueble == id);
        }
    }
}
