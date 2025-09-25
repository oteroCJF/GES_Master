using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF.Sharp;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface ITableroAdministradorSharp
    {
        RespuestaTableroAdminSharp TableroGraficasSharp();
    }

    public class TableroAdministradorSharp : ITableroAdministradorSharp
    {
        private readonly BD_HerramientasDGSGContext context;

        public TableroAdministradorSharp(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public RespuestaTableroAdminSharp TableroGraficasSharp()
        {
            RespuestaTableroAdminSharp respuesta = new RespuestaTableroAdminSharp();

            List<MarcaModeloSharp> consulta = context.InventarioSHARP
                                                     .GroupBy(x => new
                                                     {
                                                         Marca = x.fcMcanufacturer,
                                                         Modelo = x.fcModeloImpresora
                                                     })
                                                     .Select(x => new MarcaModeloSharp
                                                     {
                                                         Marca = x.Key.Marca,
                                                         Modelo = x.Key.Modelo,
                                                         Total = x.Count()
                                                     })
                                                     .OrderBy(x => x.Marca)
                                                     .ToList();

            respuesta.TotalRegistro = context.InventarioSHARP.Select(x => new { x.pkImpresora }).Count();
            respuesta.ListaMarcas = consulta;
            //circuitos

            var query = (from inv in context.InventarioSHARP
                        join inm in context.InmuebleIDTEL on inv.fcIDInmueble equals inm.fnIDTEL.ToString()
                        join est in context.CTEstadoRep on inm.fnCircuito equals est.fiCircuito
                        group inv by new { est.fcNombre, inv.fdRegistroResguardo } into x
                        select new CircuitoDatos
                        {
                            Estado = x.Key.fcNombre,
                            Total = x.Count(),
                            ConDocumento = x.Where(q=>q.fdRegistroResguardo.HasValue).Count()
                        })
                        .ToList();

            respuesta.ListaCircuito = query;

            return respuesta;
        }
    }
}
