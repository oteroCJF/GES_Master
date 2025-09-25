using DGSG.Core.ViewModel.ImpresorasKonika;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IImpresorasRepository
    {
        IQueryable<RetiroImpKonika> busqueda(string text);
        ImpresoraRetiro detalleRetiroGuid(string guid);
        ImpresoraRetiro detalleRetiro(int id);
        int ActualizarFecha(int id, bool contadores, bool borrado, bool papel, bool cable, string guid, string observaciones);
        int InsertArchivo(int id, string guid, string nombre, string usuarioDA);
        RetiroImpKonika busquedaPorGuid(string guid);
        int LiberacionEquipoFecha(int id, string nombreAD);
        int updateArchivoDocumentacionKonika(int id, string guid, string nombre, string usuarioDA);
        ImpresoraRetiro detalleRetiroGuidDocumentacion(string guid);
        ImpresoraEdit selectEditId(int id);
        int editarImpB(ImpresoraEdit edit);
        ExpandoObject GetTableroRetiro();
        List<string> ListaEstadosRep();
        ExpandoObject GetTableroRetiroCDMX();
        List<object> ListaEstadosRepCierre();
        List<object> CiudadesPorEstado(string estado);
        List<object> CierrePorCiudad(string ciudad);
        int InsertCierreDoc(string ciudad, string guid, string nombreO, string usuarioDA);
    }

    public class ImpresorasRepository : IImpresorasRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public ImpresorasRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public IQueryable<RetiroImpKonika> busqueda(string text)
        {
            var query = (from retiro in context.RetiroImpKonika
                         where retiro.fcSerie.Contains(text)
                         select new RetiroImpKonika()
                         {
                             pkRetiroImpKonika = retiro.pkRetiroImpKonika,
                             fcModelo = retiro.fcModelo,
                             fcSerie = retiro.fcSerie,
                             //fcNombreEdificio = retiro.fcNombreEdificio,
                             fcInmueble = retiro.fcInmueble,
                             //fcArea = retiro.fcArea,
                             //fcDomicilio = retiro.fcDomicilio,
                             //fcColonia = retiro.fcColonia,
                             //fcCodigoPostal = retiro.fcCodigoPostal,
                             //fcCiudad = retiro.fcCiudad,
                             fcEstado = retiro.fcEstado,
                             //fcStatus = retiro.fcStatus,
                             //fcObservaciones = retiro.fcObservaciones,
                             //fdCargado = retiro.fdCargado,
                             //fdResguardo = retiro.fdResguardo,
                             //fcGuidValidacion = retiro.fcGuidValidacion,
                             //fcUsuario = retiro.fcUsuario
                         })
                         .Take(10);
            return query;
        }

        public ImpresoraRetiro detalleRetiro(int id)
        {
            var query = (from retiro in context.RetiroImpKonika
                         from docBaja in context.RetiroImpKonikaDocBajaOp
                            .Where(x => x.fkRetiroImpKonika == retiro.pkRetiroImpKonika).DefaultIfEmpty()
                         where retiro.pkRetiroImpKonika.Equals(id)
                         select new ImpresoraRetiro()
                         {
                             Id = retiro.pkRetiroImpKonika,
                             Tipo = retiro.fcTipo,
                             Modelo = retiro.fcModelo,
                             Serie = retiro.fcSerie,
                             Inmueble = retiro.fcInmueble,
                             Domicilio = retiro.fcDomicilio,
                             Colonia = retiro.fcColonia,
                             CodigoPostal = retiro.fcCodigoPostal,
                             Ciudad = retiro.fcCiudad,
                             Estado = retiro.fcEstado,
                             FechaCargado = retiro.fdCargado,
                             FechaResguardo = retiro.fdResguardo,
                             GuidValidacion = retiro.fcGuidValidacion,
                             Usuario = retiro.fcUsuario,
                             DocBajaOperativa = docBaja.fcGuid,
                             FechaDocBajaOperativa = docBaja.fdCarga,
                             FechaLiberacionEquipo = retiro.fdLiberacionEquipo,
                             UsuarioRetiro = retiro.fcUsuarioLiberacion,
                             Contadores = retiro.flContadores ?? false,
                             Borrado = retiro.flBorrado ?? false,
                             RetiroPapel = retiro.flRetiroPapel ?? false,
                             RetiroCableDatos = retiro.flRetiroCableDatos ?? false,
                             ArchivoGeneralKonika = docBaja.fcGuidContadores,
                             FechaArchivoGeneralKonika = docBaja.fdContadores,
                             Observaciones = retiro.fcObservaciones
                         })
                        .SingleOrDefault();

            return query;
        }

        public ImpresoraRetiro detalleRetiroGuid(string guid)
        {
            var query = (from retiro in context.RetiroImpKonika
                         from docBaja in context.RetiroImpKonikaDocBajaOp
                            .Where(x => x.fkRetiroImpKonika == retiro.pkRetiroImpKonika).DefaultIfEmpty()
                         where docBaja.fcGuid.Equals(guid)
                         select new ImpresoraRetiro()
                         {
                             Id = retiro.pkRetiroImpKonika,
                             Modelo = retiro.fcModelo,
                             Serie = retiro.fcSerie,
                             Inmueble = retiro.fcInmueble,
                             Domicilio = retiro.fcDomicilio,
                             Colonia = retiro.fcColonia,
                             CodigoPostal = retiro.fcCodigoPostal,
                             Ciudad = retiro.fcCiudad,
                             Estado = retiro.fcEstado,
                             FechaCargado = retiro.fdCargado,
                             FechaResguardo = retiro.fdResguardo,
                             GuidValidacion = retiro.fcGuidValidacion,
                             Usuario = retiro.fcUsuario,
                             DocBajaOperativa = docBaja.fcGuid,
                             FechaDocBajaOperativa = docBaja.fdCarga,
                             ArchivoGeneralKonika = docBaja.fcGuidContadores
                         })
                        .SingleOrDefault();

            return query;
        }

        public ImpresoraRetiro detalleRetiroGuidDocumentacion(string guid)
        {
            var query = (from retiro in context.RetiroImpKonika
                         from docBaja in context.RetiroImpKonikaDocBajaOp
                            .Where(x => x.fkRetiroImpKonika == retiro.pkRetiroImpKonika).DefaultIfEmpty()
                         where docBaja.fcGuidContadores.Equals(guid)
                         select new ImpresoraRetiro()
                         {
                             Id = retiro.pkRetiroImpKonika,
                             Modelo = retiro.fcModelo,
                             Serie = retiro.fcSerie,
                             Inmueble = retiro.fcInmueble,
                             Domicilio = retiro.fcDomicilio,
                             Colonia = retiro.fcColonia,
                             CodigoPostal = retiro.fcCodigoPostal,
                             Ciudad = retiro.fcCiudad,
                             Estado = retiro.fcEstado,
                             FechaCargado = retiro.fdCargado,
                             FechaResguardo = retiro.fdResguardo,
                             GuidValidacion = retiro.fcGuidValidacion,
                             Usuario = retiro.fcUsuario,
                             DocBajaOperativa = docBaja.fcGuid,
                             FechaDocBajaOperativa = docBaja.fdCarga,
                             ArchivoGeneralKonika = docBaja.fcGuidContadores
                         })
                        .SingleOrDefault();

            return query;
        }

        public int ActualizarFecha(int id, bool contadores, bool borrado, bool papel, bool cable, string guid, string observaciones)
        {
            RetiroImpKonika konika = context.RetiroImpKonika.FirstOrDefault(x => x.pkRetiroImpKonika == id);
            if (konika != null)
            {
                konika.fdResguardo = DateTime.Now;
                konika.fcGuidValidacion = guid;
                konika.flContadores = contadores;
                konika.flBorrado = borrado;
                konika.flRetiroPapel = papel;
                konika.flRetiroCableDatos = cable;
                konika.fcObservaciones = (observaciones == null) ? "" : observaciones;

                context.RetiroImpKonika.Update(konika);

                return context.SaveChanges();
            }
            else
                throw new Exception("Equipo no se encontró");
        }
        public RetiroImpKonika busquedaPorGuid(string guid)
        {
            var query = context.RetiroImpKonika
                        .Where(x => x.fcGuidValidacion == guid)
                        .FirstOrDefault();

            return query;
        }
        public int InsertArchivo(int id, string guid, string nombre, string usuarioDA)
        {
            RetiroImpKonikaDocBajaOp bajaOp = new RetiroImpKonikaDocBajaOp()
            {
                fkRetiroImpKonika = id,
                fcGuid = guid,
                fdCarga = DateTime.Now,
                fcNombreOriginal = nombre,
                fcUsuario = usuarioDA
            };

            context.RetiroImpKonikaDocBajaOp.Add(bajaOp);
            return context.SaveChanges();
        }
        public int updateArchivoDocumentacionKonika(int id, string guid, string nombre, string usuarioDA)
        {

            RetiroImpKonikaDocBajaOp docBajaOp = context.RetiroImpKonikaDocBajaOp.FirstOrDefault(x => x.fkRetiroImpKonika == id);
            docBajaOp.fcGuidContadores = guid;
            docBajaOp.fcNombreOriginalCont = nombre;
            docBajaOp.fdContadores = DateTime.Now;
            docBajaOp.fcUsuarioContadores = usuarioDA;

            context.RetiroImpKonikaDocBajaOp.Update(docBajaOp);
            return context.SaveChanges();
        }
        public int LiberacionEquipoFecha(int id, string nombreAD)
        {
            RetiroImpKonika konika = context.RetiroImpKonika.FirstOrDefault(x => x.pkRetiroImpKonika == id);
            if (konika != null)
            {
                konika.fdLiberacionEquipo = DateTime.Now;
                konika.fcUsuarioLiberacion = nombreAD;

                context.RetiroImpKonika.Update(konika);

                return context.SaveChanges();
            }
            else
                throw new Exception("Equipo no se encontró");
        }
        public ImpresoraEdit selectEditId(int id)
        {
            var query = (from imp in context.RetiroImpKonika
                         where imp.pkRetiroImpKonika == id
                         select new ImpresoraEdit()
                         {
                             Id = imp.pkRetiroImpKonika,
                             Tipo = imp.fcTipo,
                             Modelo = imp.fcModelo,
                             Serie = imp.fcSerie,
                             Inmueble = imp.fcInmueble,
                             Domicilio = imp.fcDomicilio,
                             Colonia = imp.fcColonia,
                             CodigoPostal = imp.fcCodigoPostal,
                             Ciudad = imp.fcCiudad,
                             Estado = imp.fcEstado,
                             ListaEstados = context.CTEstadoRep.Select(x => x.fcNombre).ToList()
                         })
                         .FirstOrDefault();

            return query;
        }

        public List<string> ListaEstadosRep()
        {
            return context.CTEstadoRep
                          .OrderBy(i => i.fcNombre)
                          .Select(x => x.fcNombre.ToUpper())
                          .ToList();
        }

        public List<object> ListaEstadosRepCierre()
        {
            //return context.RetiroImpKonika
            //              .OrderBy(i => i.fcEstado)
            //              .Select(x => x.fcEstado.ToUpper())
            //              .GroupBy(v=>v.)
            //              .ToList();

            return (from retiro in context.RetiroImpKonika
                    group retiro.fcEstado by retiro.fcEstado into g
                    orderby g.Key
                    select new { g.Key })
                   .ToList<object>();
        }

        public List<object> CiudadesPorEstado(string estado)
        {
            return (from retiro in context.RetiroImpKonika
                    where retiro.fcEstado.Equals(estado)
                    group retiro.fcCiudad by retiro.fcCiudad into g
                    select new { g.Key })
                    .ToList<object>();
        }

        public List<object> CierrePorCiudad(string ciudad)
        {
            var query = (from cierre in context.CierreKonikaInmueble
                             //join cierre in context.CierreKonikaInmueble on retiro.fcCiudad equals cierre.fcCiudad into g
                             //from c in g.DefaultIfEmpty()
                         where cierre.fcCiudad.Equals(ciudad)
                         select new
                         {
                             guid = cierre.fcGuid,
                             nombre = cierre.fcNombreOriginal
                         })
                        .ToList<object>();
            return query;
        }

        public int editarImpB(ImpresoraEdit edit)
        {
            RetiroImpKonika retiroImp = context.RetiroImpKonika.FirstOrDefault(x => x.pkRetiroImpKonika == edit.Id);

            try
            {
                if (retiroImp != null)
                {
                    retiroImp.fcInmueble = edit.Inmueble;
                    retiroImp.fcDomicilio = edit.Domicilio;
                    retiroImp.fcColonia = edit.Colonia;
                    retiroImp.fcCodigoPostal = edit.CodigoPostal;
                    retiroImp.fcCiudad = edit.Ciudad;
                    retiroImp.fcEstado = edit.Estado;

                    context.RetiroImpKonika.Update(retiroImp);

                    return context.SaveChanges();
                }
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public ExpandoObject GetTableroRetiro()
        {
            //var queryTodos = context.RetiroImpKonika
            //                        .Select(x => new
            //                        {
            //                            x.fcTipo,
            //                            x.fcModelo,
            //                            x.fcEstado,
            //                            x.fdLiberacionEquipo,
            //                            x.fdResguardo
            //                        })
            //                        .ToList();

            var queryTodos = (from imp in context.RetiroImpKonika
                              join doc in context.RetiroImpKonikaDocBajaOp on imp.pkRetiroImpKonika equals doc.fkRetiroImpKonika into g
                              from doc in g.DefaultIfEmpty()
                              select new ResultadoTableroRetiro
                              {
                                  fcTipo = imp.fcTipo,
                                  fcModelo = imp.fcModelo,
                                  fcEstado = imp.fcEstado,
                                  fdLiberacionEquipo = imp.fdLiberacionEquipo,
                                  fdResguardo = imp.fdResguardo,
                                  fechaDocBajaOp = doc.fdCarga
                              });

            var total = queryTodos.Count();
            var totalLiberados = queryTodos.Where(x => x.fdLiberacionEquipo.HasValue).Count();
            var totalBajaOp = queryTodos.Where(x => x.fdResguardo.HasValue).Count();
            var totalDocBajaOp = queryTodos.Where(x => x.fechaDocBajaOp.HasValue).Count();
            var modelos = queryTodos.GroupBy(x => x.fcModelo)
                                    .Select(x => new
                                    {
                                        modelo = x.Key,
                                        cantidad = x.Count(),
                                        pendiente = x.Where(z => !z.fdResguardo.HasValue).Count(),
                                        firmado = x.Where(z => z.fdResguardo.HasValue).Count(),
                                        liberado = x.Where(z => z.fdLiberacionEquipo.HasValue).Count(),
                                        docBajaOp = x.Where(z => z.fechaDocBajaOp.HasValue).Count()                                        
                                    })
                                    .ToList();

            var estadosRep = queryTodos.GroupBy(x => x.fcEstado)
                                       .Select(x => new
                                       {
                                           estado = x.Key,
                                           cantidad = x.Count(),
                                           pendiente = x.Where(z => !z.fdResguardo.HasValue).Count(),
                                           firmado = x.Where(z => z.fdResguardo.HasValue).Count(),
                                           liberado = x.Where(z => z.fdLiberacionEquipo.HasValue).Count(),
                                           docBajaOp = x.Where(z => z.fechaDocBajaOp.HasValue).Count()
                                       })
                                       .ToList();

            var liberadoDias = queryTodos
                                    .Where(x => x.fdLiberacionEquipo.HasValue)
                                    .GroupBy(x => new { x.fdLiberacionEquipo.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fdLiberacionEquipo.HasValue).Count()
                                    })
                                    .ToList();

            var fimadoDias = queryTodos
                                    .Where(x => x.fdResguardo.HasValue)
                                    .GroupBy(x => new { x.fdResguardo.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fdResguardo.HasValue).Count()
                                    })
                                    .ToList();

            var documentoDias = queryTodos
                                    .Where(x => x.fechaDocBajaOp.HasValue)
                                    .GroupBy(x => new { x.fechaDocBajaOp.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fechaDocBajaOp.HasValue).Count()
                                    })
                                    .ToList();

            dynamic tablero = new ExpandoObject();
            tablero.total = total;
            tablero.totalLiberados = totalLiberados;
            tablero.totalBajaOp = totalBajaOp;
            tablero.modelos = modelos;
            tablero.estadosRep = estadosRep;
            tablero.totalDocBajaOp = totalDocBajaOp;
            tablero.liberadoDias = liberadoDias;
            tablero.fimadoDias = fimadoDias;
            tablero.documentoDias = documentoDias;

            return tablero;
        }
        public ExpandoObject GetTableroRetiroCDMX()
        {
            var queryTodos = (from imp in context.RetiroImpKonika
                              join doc in context.RetiroImpKonikaDocBajaOp on imp.pkRetiroImpKonika equals doc.fkRetiroImpKonika into g
                              from doc in g.DefaultIfEmpty()
                              where imp.fcEstado.Equals("CIUDAD DE MÉXICO")
                              || (imp.fcEstado.Equals("ESTADO DE MÉXICO") && imp.fcCiudad.Equals("NAUCALPAN"))
                              || (imp.fcEstado.Equals("ESTADO DE MÉXICO") && imp.fcCiudad.Equals("CD. NEZAHUALCOYOTL"))
                              select new ResultadoTableroRetiroCDMX
                              {
                                  fcTipo = imp.fcTipo,
                                  fcModelo = imp.fcModelo,
                                  fcEdificio = imp.fcEdificio,
                                  fdLiberacionEquipo = imp.fdLiberacionEquipo,
                                  fdResguardo = imp.fdResguardo,
                                  fechaDocBajaOp = doc.fdCarga
                              });

            var total = queryTodos.Count();
            var totalLiberados = queryTodos.Where(x => x.fdLiberacionEquipo.HasValue).Count();
            var totalBajaOp = queryTodos.Where(x => x.fdResguardo.HasValue).Count();
            var totalDocBajaOp = queryTodos.Where(x => x.fechaDocBajaOp.HasValue).Count();
            var modelos = queryTodos.GroupBy(x => x.fcModelo)
                                    .Select(x => new
                                    {
                                        modelo = x.Key,
                                        cantidad = x.Count(),
                                        pendiente = x.Where(z => !z.fdResguardo.HasValue).Count(),
                                        firmado = x.Where(z => z.fdResguardo.HasValue).Count(),
                                        liberado = x.Where(z => z.fdLiberacionEquipo.HasValue).Count(),
                                        docBajaOp = x.Where(z => z.fechaDocBajaOp.HasValue).Count()
                                    })
                                    .ToList();

            var edificios = queryTodos.GroupBy(x => x.fcEdificio)
                                       .Select(x => new
                                       {
                                           edificio = x.Key,
                                           cantidad = x.Count(),
                                           pendiente = x.Where(z => !z.fdResguardo.HasValue).Count(),
                                           firmado = x.Where(z => z.fdResguardo.HasValue).Count(),
                                           liberado = x.Where(z => z.fdLiberacionEquipo.HasValue).Count(),
                                           docBajaOp = x.Where(z => z.fechaDocBajaOp.HasValue).Count()
                                       })
                                       .ToList();

            var liberadoDias = queryTodos
                                    .Where(x => x.fdLiberacionEquipo.HasValue)
                                    .GroupBy(x => new { x.fdLiberacionEquipo.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fdLiberacionEquipo.HasValue).Count()
                                    })
                                    .ToList();

            var fimadoDias = queryTodos
                                    .Where(x => x.fdResguardo.HasValue)
                                    .GroupBy(x => new { x.fdResguardo.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fdResguardo.HasValue).Count()
                                    })
                                    .ToList();

            var documentoDias = queryTodos
                                    .Where(x => x.fechaDocBajaOp.HasValue)
                                    .GroupBy(x => new { x.fechaDocBajaOp.Value.Date })
                                    .Select(x => new
                                    {
                                        fecha = x.Key,
                                        cantidad = x.Where(q => q.fechaDocBajaOp.HasValue).Count()
                                    })
                                    .ToList();

            dynamic tablero = new ExpandoObject();
            tablero.total = total;
            tablero.totalLiberados = totalLiberados;
            tablero.totalBajaOp = totalBajaOp;
            tablero.modelos = modelos;
            tablero.edificios = edificios;
            tablero.totalDocBajaOp = totalDocBajaOp;
            tablero.liberadoDias = liberadoDias;
            tablero.fimadoDias = fimadoDias;
            tablero.documentoDias = documentoDias;

            return tablero;
        }
        public ExpandoObject busquedaRetiroEstado(string estado)
        {
            var query = from resguardo in context.RetiroImpKonika
                        join retiroImp in context.RetiroImpKonikaDocBajaOp on resguardo.pkRetiroImpKonika equals retiroImp.fkRetiroImpKonika into g
                        from result in g.DefaultIfEmpty()
                        join salida in context.SalidaImpKonica on resguardo.pkRetiroImpKonika equals salida.fkRetiroImpKonica into ss
                        from s in ss.DefaultIfEmpty()
                        select new EstadoRepRetiro { };


            ExpandoObject x = new ExpandoObject();

            return x;
        }
        public int InsertCierreDoc(string ciudad, string guid, string nombreO, string usuarioDA)
        {
            CierreKonikaInmueble documentoCierre = new CierreKonikaInmueble()
            {
                fcCiudad = ciudad,
                fcGuid = guid,
                fcNombreOriginal = nombreO,
                fdRegistro = DateTime.Now,
                fcUsuario = usuarioDA
            };

            context.CierreKonikaInmueble.Add(documentoCierre);
            return context.SaveChanges();
        }
    }
}
