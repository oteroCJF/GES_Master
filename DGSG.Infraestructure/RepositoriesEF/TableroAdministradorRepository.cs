using DGSG.Infraestructure.Model;
using System.Dynamic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public class TableroAdministradorRepository : ITableroAdministradorRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public TableroAdministradorRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public ExpandoObject TableroAdministradorResguardos(int proyecto)
        {
            var rTodos = context.ResguardoTelefoniaCJF.Select(x => new
            {
                MDM = x.MDM == true ? true : false,
                x.CambioSIM,
                x.FechaResguardo,
                x.Clave,
                x.NombreInmueble,
                x.Perfil,
                x.Puesto,
                x.Marca,
                x.Modelo,
                x.FkProyecto
            }).Where(x => x.FkProyecto == proyecto)
            .ToList();

            var cantCargados = rTodos.Count();
            var cantFirmados = rTodos.Where(x => x.FechaResguardo.HasValue).Count();
            var cantCambioSIM = rTodos.Where(x => x.CambioSIM == true).Count();
            var cantMDM = rTodos.Where(x => x.MDM == true).Count();

            var perfiles = rTodos.GroupBy(x => x.Perfil)
                                 .Select(x => new { perfil = x.Key, cantidad = x.Count() })
                                 .ToList();

            var puesto = rTodos.GroupBy(x => x.Puesto)
                                 .Select(x => new { puesto = x.Key, cantidad = x.Count() })
                                 .ToList();

            var marcaModelos = rTodos.GroupBy(x => new { x.Marca, x.Modelo })
                                 .Select(x => new { marca = x.Key.Marca, modelo = x.Key.Modelo, cantidad = x.Count() })
                                 .ToList();

            var inmuebles = rTodos.GroupBy(x => new { x.Clave, x.NombreInmueble })
                                  .Select(x => new
                                  {
                                      clave = x.Key.Clave,
                                      inmueble = x.Key.NombreInmueble,
                                      totalFirmados = x.Where(q => q.FechaResguardo.HasValue).Count(),
                                      totalPendiente = x.Where(q => !q.FechaResguardo.HasValue).Count()
                                  })
                                  .ToList();

            var firmadosDias = rTodos
                                    .Where(x => x.FechaResguardo.HasValue)
                                    .GroupBy(x => new { x.FechaResguardo.Value.Date })
                                    .OrderBy(r=>r.Key.Date)
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.FechaResguardo.HasValue).Count()
                                    })
                                    .ToList();

            dynamic tablero = new ExpandoObject();
            tablero.cantCargados = cantCargados;
            tablero.cantFirmados = cantFirmados;
            tablero.cantCambioSIM = cantCambioSIM;
            tablero.cantMDM = cantMDM;
            tablero.perfiles = perfiles;
            tablero.puesto = puesto;
            tablero.marcaModelos = marcaModelos;
            tablero.inmuebles = inmuebles;
            tablero.firmadosDias = firmadosDias;

            //var rTodos = context.ResguardoTelefoniaCJF.Select(x=> new { x.Id }).ToList();

            return tablero;
        }
    }
}