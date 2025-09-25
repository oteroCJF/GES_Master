using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using DGSG.Infraestructure.ModelEF.Sharp;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface ISharpRepository
    {
        InventarioSHARPEF DetalleId(int id);
        int ActualizarRegistroPDF(int id, string observaciones, string user, string fcArchivoGuid, string fcArchivoNombreOrig, int contadorInicial, DateTime fechaAlta);
        InventarioSHARP BuscarGuid(string guid);
        ContadorMes contadorXmes(int pkImpresora, DateTime fContador);
        ContadorMes contadorXmesAdministracion(int pkImpresora, DateTime fContador);
        int registrarContadorXmes(int fkImpresora, string guid, string nombreOriginal, DateTime fdContador, int fnContador, int fnContadorMono, int fnContadorColor, int fnTamano, DateTime fdDocumentoCargado, string usr, int fnContadorDuplex);
        int registrarAdminContadorXmes(int fkImpresora, string guid, string nombreOriginal, DateTime fdContador, int fnContador, int fnContadorMono, int fnContadorColor, int fnTamano, DateTime fdDocumentoCargado, string usr, int contadorDuplex);
        ContadorSHARP BuscarContadorGuid(string guid);
        ContadorAdministracion BuscarContadorAdminGuid(string guid);
        InventarioSharpEdit busquedaInvEdit(int id);
        int updateInventarioSharp(int pkImpresora, string fcOrgano, string fcInmueble, string fcUbicacionDetalle, string fcEstado, string fcCiudad, string fcDomicilio, string fcIDInmueble);
        ExpandoObject GetTablero();
        IQueryable<InventarioSHARP> Busqueda(string serie);
        InmuebleIDTELEF getInfoInmueble(int idTel);
        int agregarInventarioSharp(InventarioAgregarSharp sharp, string usuario);
        List<SelectListItem> GetMarcas();
        List<SelectListItem> GetModelo(int id);
        InmuebleIdSharpInventarioAgregar getInfoInmuebleSharp(int idTel);
        bool ExisteSerie(string serie);
        IQueryable<object> ListaImpresoras(string searchString);
        object BusquedaSerieImpresora(string serie);
        int ReubicacionInventarioSharp(InventarioSharpReubicarPost reubicarPost, string usuario);
        int InsertResguardoReubicacion(int pkInventarioReubicacion, string nombreArchivo, string usuario, string guidArchivo);
        int InsertReubicacion(int pkInventarioReubicacion, string nombreArchivo, string usuario, string guidArchivo);
        InventarioSHARPReubicacion BuscarGuidResguardoReubicaciones(string guid, int tipo);
        InventarioSharpEditAdmin EditAdminSharpId(int id);
        int quitarContadorSharp(int id);
        int quitarContadorAdministracion(int id);
        ContadorSHARP buscarContadorSharp(int id);
        ContadorAdministracion buscarContadorAdministracion(int id);
        InventarioSHARP buscarResguardo(int id);
        int actualizarInventarioSharpResguardo(int id);
        InventarioSHARPReubicacion BuscarInventarioSharpReubicacion(int id);
        int actualizarInventarioReubicacionSharpResguardo(int id);
        int actualizarInventarioReubicacionSharpReub(int id);
        object consultaquery(DateTime fechaI, DateTime fechaF);
    }

    public class SharpRepository : ISharpRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public SharpRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public ExpandoObject GetTablero()
        {
            var query = (from imp in context.InventarioSHARP
                             //join cont in context.ContadorSHARP on imp.pkImpresora equals cont.fkImpresora into res
                             //from cont in res.DefaultIfEmpty()
                         select new ResultadoTableroSharp
                         {
                             fcModelo = imp.fcModeloImpresora,
                             fcSerie = imp.fcSerieImpresora,
                             fcEstado = imp.fcEstado,
                             fcManufacturer = imp.fcMcanufacturer,
                             fdRegistroResguardo = imp.fdRegistroResguardo,
                             fnContadorInicial = imp.fnContadorInicial
                         });
            //Cuantas impresoras hay
            var total = query.Count();
            //Cuantas impresoras han actualizado su contador
            var totalActualizados = query.Where(x => x.fnContadorInicial.HasValue).Count();
            //Agrupar impresoras por modelo, devuelve total de impresoras de X modelo, y cuantas pendientes por actualizar
            var modelos = query.GroupBy(x => x.fcModelo)
                .Select(x => new
                {
                    modelo = x.Key,
                    cantidad = x.Count(),
                    pendiente = x.Where(y => !y.fnContadorInicial.HasValue || y.fnContadorInicial.Equals(0)).Count()

                }).ToList();
            //Agrupar impresoras por Estado, devuelve total de impresoras por Estado, y cuantas pendientes por actualizar
            var estados = query.GroupBy(x => x.fcEstado)
                .Select(x => new
                {
                    estado = x.Key,
                    cantidad = x.Count(),
                    pendiente = x.Where(y => !y.fnContadorInicial.HasValue || y.fnContadorInicial.Equals(0)).Count()
                }).ToList();
            //Agrupar impresoras por fabricante, devuelve total impresoras de X fabricante
            var fabricante = query.GroupBy(x => x.fcManufacturer)
                .Select(x => new
                {
                    fabricante = x.Key,
                    totales = x.Count(),
                    cantidad = x.Where(y => y.fcManufacturer.Equals("HP") || y.fcManufacturer.Equals("Sharp") || y.fcManufacturer.Equals("SHARP")
                                    || y.fcManufacturer.Equals("sharp") || y.fcManufacturer.Equals("hp") || y.fcManufacturer.Equals("Hp")).Count()
                }).ToList();

            //ActualizadoDias
            var actualizadoDias = query
                .Where(x => x.fdRegistroResguardo.HasValue)
                .GroupBy(x => new { x.fdRegistroResguardo.Value.Date })
                .OrderBy(r => r.Key.Date)
                .Select(x => new
                {
                    fecha = x.Key,
                    cantidad = x.Where(f => f.fdRegistroResguardo.HasValue).Count()
                })
                //.OrderBy(x => x.fecha)
                .ToList();

            dynamic tablero = new ExpandoObject();
            tablero.total = total;
            tablero.totalActualizados = totalActualizados;
            tablero.modelos = modelos;
            tablero.estados = estados;
            tablero.fabricante = fabricante;
            tablero.actualizadoDias = actualizadoDias;

            return tablero;
        }


        public IQueryable<InventarioSHARP> Busqueda(string serie)
        {
            var lista = (from impre in context.InventarioSHARP
                         where impre.fcSerieImpresora.Contains(serie)
                         select new InventarioSHARP()
                         {
                             pkImpresora = impre.pkImpresora,
                             fcStatus = impre.fcStatus,
                             fcFolio = impre.fcFolio,
                             fcMcanufacturer = impre.fcMcanufacturer,
                             fcDetalle = impre.fcDetalle,
                             fcModeloImpresora = impre.fcModeloImpresora,
                             fcSerieImpresora = impre.fcSerieImpresora,
                             fcIDInmueble = impre.fcIDInmueble,
                             fcOrgano = impre.fcOrgano,
                             fcInmueble = impre.fcInmueble,
                             fcDomicilio = impre.fcDomicilio,
                             fcTelefono = impre.fcTelefono,
                             fcCiudad = impre.fcCiudad,
                             fcEstado = impre.fcEstado,
                             fcContactoCJF = impre.fcContactoCJF,
                             fcCargoCJF = impre.fcCargoCJF,
                             fcContactoEmailCJF = impre.fcContactoEmailCJF,
                             fcExpedienteCJF = impre.fcExpedienteCJF,
                             fcResguardanteCJF = impre.fcResguardanteCJF,
                             fiResguardoSharpCorrecto = impre.fiResguardoSharpCorrecto,
                             fdRegistroResguardo = impre.fdRegistroResguardo,
                             fcUsuarioRegistroResguardo = impre.fcUsuarioRegistroResguardo,
                         })
                         .Take(10);
            return lista;
        }
        public InventarioSHARPEF DetalleId(int id)
        {
            var i = context.InventarioSHARP.Where(x => x.pkImpresora == id)
                          .Select(q => new InventarioSHARPEF
                          {
                              pkImpresora = q.pkImpresora,
                              fcMcanufacturer = q.fcMcanufacturer,
                              fcIPAddress = q.fcIPAddress,
                              fiContador = q.fiContador,
                              fcDetalle = q.fcDetalle,
                              fcModeloImpresora = q.fcModeloImpresora,
                              fcSerieImpresora = q.fcSerieImpresora,
                              fcUbicacionDetalle = q.fcUbicacionDetalle,
                              dtFechaAsignacion = q.dtFechaAsignacion,
                              fcIDInmueble = q.fcIDInmueble,
                              fcOrgano = q.fcOrgano,
                              fcInmueble = q.fcInmueble,
                              fcDomicilio = q.fcDomicilio,
                              fcCiudad = q.fcCiudad,
                              fcEstado = q.fcEstado,
                              fiResguardoSharpCorrecto = q.fiResguardoSharpCorrecto,
                              fdRegistroResguardo = q.fdRegistroResguardo,
                              fcUsuarioRegistroResguardo = q.fcUsuarioRegistroResguardo,
                              fcArchivoGuid = q.fcArchivoGuid,
                              fcObservaciones = q.fcObservaciones,
                              fdAltaEquipo = q.fdAltaEquipo,
                              fnContadorInicial = q.fnContadorInicial,
                              ListaReubicaciones = context.InventarioSHARPReubicacion
                                                          .Where(x => x.fkInventarioSharp == q.pkImpresora)
                                                          .ToList()
                          })
                          .FirstOrDefault();
            return i;
        }

        public int ActualizarRegistroPDF(int id, string observaciones, string user, string fcArchivoGuid, string fcArchivoNombreOrig, int contadorInicial, DateTime fechaAlta)
        {
            InventarioSHARP inventario = context.InventarioSHARP
                                                .Where(x => x.pkImpresora == id)
                                                .FirstOrDefault();

            if (inventario != null)
            {
                //inventario.fiResguardoSharpCorrecto = Convert.ToBoolean(fiR);
                inventario.fcObservaciones = observaciones;
                inventario.fdRegistroResguardo = DateTime.Now;
                inventario.fcUsuarioRegistroResguardo = user;
                inventario.fcArchivoGuid = fcArchivoGuid;
                inventario.fcArchivoNombreOrig = fcArchivoNombreOrig;
                inventario.fnContadorInicial = contadorInicial;
                inventario.fdAltaEquipo = fechaAlta;

                context.InventarioSHARP.Update(inventario);
                return context.SaveChanges();
            }
            else
                return 0;
        }

        public InventarioSHARP BuscarGuid(string guid)
        {
            return context.InventarioSHARP.Where(x => x.fcArchivoGuid == guid)
                                          .FirstOrDefault();
        }

        public InventarioSHARPReubicacion BuscarGuidResguardoReubicaciones(string guid, int tipo)
        {
            //resguardo-reubicacion
            if (tipo == 1)
            {
                return context.InventarioSHARPReubicacion
                              .Where(x => x.fcArchivoGuidResguardo == guid)
                              .FirstOrDefault();
            }
            else//reubicacion
            {
                return context.InventarioSHARPReubicacion
                              .Where(x => x.fcArchivoGuidReubicacion == guid)
                               .FirstOrDefault();
            }

        }

        public ContadorSHARP BuscarContadorGuid(string guid)
        {
            return context.ContadorSHARP.Where(x => x.fcGuid == guid)
                                          .FirstOrDefault();
        }

        public ContadorAdministracion BuscarContadorAdminGuid(string guid)
        {
            return context.ContadorAdministracion.Where(x => x.fcGuid == guid)
                                          .FirstOrDefault();
        }

        public ContadorMes contadorXmes(int pkImpresora, DateTime fContador)
        {
            var contadorXmes = (from inv in context.InventarioSHARP
                                join c in context.ContadorSHARP on inv.pkImpresora equals c.fkImpresora
                                where c.fdContador.Month == fContador.Month
                                && c.fdContador.Year == fContador.Year && inv.pkImpresora == pkImpresora
                                select new ContadorMes
                                {
                                    fkImpresora = c.fkImpresora,
                                    fcGuid = c.fcGuid,
                                    //fcNombreOriginal = c.fcNombreOriginal,
                                    fdContador = c.fdContador,
                                    fnContador = c.fnContador,
                                    fnContadorDuplex = c.fnContadorDuplex,
                                    fnContadorColor = c.fnContadorColor,
                                    fnContadorMono = c.fnContadorMono,
                                    fnTamano = c.fnTamano,
                                    fdDocumentoCargado = c.fdDocumentoCargado,
                                    flMicas = c.flMicas ?? false
                                })
                              .FirstOrDefault();

            return contadorXmes ?? new ContadorMes(fContador, pkImpresora);
        }

        public ContadorMes contadorXmesAdministracion(int pkImpresora, DateTime fContador)
        {
            var contadorXmes = (from inv in context.InventarioSHARP
                                join c in context.ContadorAdministracion on inv.pkImpresora equals c.fkImpresora
                                where c.fdContador.Month == fContador.Month
                                && c.fdContador.Year == fContador.Year && inv.pkImpresora == pkImpresora
                                select new ContadorMes
                                {
                                    fkImpresora = c.fkImpresora,
                                    fcGuid = c.fcGuid,
                                    //fcNombreOriginal = c.fcNombreOriginal,
                                    fdContador = c.fdContador,
                                    fnContador = c.fnContador,
                                    fnContadorColor = c.fnContadorColor,
                                    fnContadorMono = c.fnContadorMono,
                                    fnContadorDuplex = c.fnContadorDuplex,
                                    fnTamano = c.fnTamano,
                                    fdDocumentoCargado = c.fdDocumentoCargado,
                                    flMicas = c.flMicas ?? false
                                })
                  .FirstOrDefault();

            return contadorXmes ?? new ContadorMes(fContador, pkImpresora);
        }

        public int registrarContadorXmes(int fkImpresora, string guid, string nombreOriginal,
            DateTime fdContador, int fnContador, int fnContadorMono, int fnContadorColor, int fnTamano,
            DateTime fdDocumentoCargado, string usr, int fnContadorDuplex)
        {
            ContadorSHARP c = new ContadorSHARP()
            {
                fcGuid = guid,
                fcNombreOriginal = nombreOriginal,
                fdContador = fdContador,
                fdDocumentoCargado = fdDocumentoCargado,
                fdRegistro = DateTime.Now,
                fkImpresora = fkImpresora,
                fnContador = 0,
                fnContadorMono = fnContadorMono,
                fnContadorColor = fnContadorColor,
                fnTamano = fnTamano,
                flMicas = false,
                fcUsuarioRegistro = usr,
                fnContadorDuplex = fnContadorDuplex
            };

            context.ContadorSHARP.Add(c);
            return context.SaveChanges();
        }

        public int registrarAdminContadorXmes(int fkImpresora, string guid, string nombreOriginal,
    DateTime fdContador, int fnContador, int fnContadorMono, int fnContadorColor, int fnTamano,
    DateTime fdDocumentoCargado, string usr, int contadorDuplex)
        {
            ContadorAdministracion c = new ContadorAdministracion()
            {
                fcGuid = guid,
                fcNombreOriginal = nombreOriginal,
                fdContador = fdContador,
                fdDocumentoCargado = fdDocumentoCargado,
                fdRegistro = DateTime.Now,
                fkImpresora = fkImpresora,
                fnContador = 0,
                fnContadorMono = fnContadorMono,
                fnContadorColor = fnContadorColor,
                fnTamano = fnTamano,
                flMicas = false,
                fcUsuarioRegistro = usr,
                fnContadorDuplex = contadorDuplex
            };

            context.ContadorAdministracion.Add(c);
            return context.SaveChanges();
        }

        public InventarioSharpEdit busquedaInvEdit(int id)
        {
            return context.InventarioSHARP.Where(x => x.pkImpresora == id)
                                          .Select(q => new InventarioSharpEdit
                                          {
                                              pkImpresora = q.pkImpresora,
                                              fcIDInmueble = q.fcIDInmueble,
                                              fcCiudad = q.fcCiudad,
                                              fcDomicilio = q.fcDomicilio,
                                              fcEstado = q.fcEstado,
                                              fcInmueble = q.fcInmueble,
                                              fcOrgano = q.fcOrgano,
                                              fcUbicacionDetalle = q.fcUbicacionDetalle,
                                              ListaEstados = context.CTEstadoRep.OrderBy(r => r.fcNombre).Select(x => x.fcNombre).ToList(),
                                              ListaIdInmueble = context.InmuebleIDTEL.OrderBy(x => x.fnIDTEL).Select(x => x.fnIDTEL.ToString()).ToList()
                                          })
                                          .FirstOrDefault();
        }

        public int updateInventarioSharp(int pkImpresora, string fcOrgano, string fcInmueble, string fcUbicacionDetalle, string fcEstado, string fcCiudad, string fcDomicilio, string fcIDInmueble)
        {
            InventarioSHARP i = context.InventarioSHARP.Where(x => x.pkImpresora == pkImpresora).FirstOrDefault();
            if (i != null)
            {
                i.fcOrgano = fcOrgano;
                i.fcInmueble = fcInmueble;
                i.fcUbicacionDetalle = fcUbicacionDetalle;
                i.fcEstado = fcEstado;
                i.fcCiudad = fcCiudad;
                i.fcDomicilio = fcDomicilio;
                i.fcIDInmueble = fcIDInmueble;

                context.InventarioSHARP.Update(i);
                return context.SaveChanges();
            }
            return 0;
        }

        public InmuebleIDTELEF getInfoInmueble(int idTel)
        {
            return context.InmuebleIDTEL.Where(x => x.fnIDTEL == idTel)
                          .Select(q => new InmuebleIDTELEF()
                          {
                              fnIDTEL = q.fnIDTEL,
                              fcDomicilio = q.fcDomicilio,
                              fcEdificio = q.fcEdificio
                          })
                          .FirstOrDefault();
        }

        //agregar inventario
        public int agregarInventarioSharp(InventarioAgregarSharp sharp, string usuario)
        {
            InventarioSHARP inventario = new InventarioSHARP()
            {
                fcMcanufacturer = context.MarcaCJF.Where(x => x.Id.ToString() == sharp.fcMcanufacturer)
                                         .Select(t => t.Nombre)
                                         .FirstOrDefault(),
                fcModeloImpresora = context.ModeloCJF.Where(x => x.Id.ToString() == sharp.fcModeloImpresora)
                                                     .Select(t => t.Nombre)
                                                     .FirstOrDefault(),
                fcSerieImpresora = sharp.fcSerieImpresora.Trim(),
                fcIDInmueble = sharp.fcIDInmueble.ToString(),
                fcOrgano = sharp.fcOrgano.Trim(),
                fcInmueble = sharp.fcInmueble,
                fcDomicilio = sharp.fcDomicilio,
                fcCiudad = sharp.fcCiudad,
                fcEstado = sharp.fcEstado,
                fcReporte = sharp.fcReporte,
                fdRegistroInventario = DateTime.Now,
                fcUsuarioRegistroInventario = usuario
            };

            context.InventarioSHARP.Add(inventario);
            context.SaveChanges();
            return inventario.pkImpresora;
        }

        //marcas
        public List<SelectListItem> GetMarcas()
        {
            return context.MarcaCJF
                .Where(x => x.Servicio == 2)
                .Select(q => new SelectListItem
                {
                    Value = q.Id.ToString(),
                    Text = q.Nombre
                })
                .ToList();
        }

        //modelos
        public List<SelectListItem> GetModelo(int id)
        {
            return context.ModeloCJF
                .Where(x => x.FkMarca == id)
                .Select(q => new SelectListItem
                {
                    Value = q.Id.ToString(),
                    Text = q.Nombre
                })
                .OrderBy(t => t.Text)
                .ToList();
        }

        public InmuebleIdSharpInventarioAgregar getInfoInmuebleSharp(int idTel)
        {
            InmuebleIdSharpInventarioAgregar inmueble = context.InmuebleIDTEL
                                                               .Where(x => x.fnIDTEL == idTel)
                          .Select(q => new InmuebleIdSharpInventarioAgregar()
                          {
                              fnIDTEL = q.fnIDTEL,
                              fcDomicilio = q.fcDomicilio,
                              fcEdificio = q.fcEdificio,
                              circuito = context.CTEstadoRep
                                                  .Where(t => t.fiCircuito.Equals(q.fnCircuito))
                                                  .Select(y => y.fiCircuito).FirstOrDefault(),
                              Estado = context.CTEstadoRep
                                              .Where(t => t.fiCircuito.Equals(q.fnCircuito))
                                              .Select(y => y.fcNombre)
                                              .FirstOrDefault()
                          })
                          .FirstOrDefault();

            inmueble.ListaCiudades = context.ddMunicipio
                                          .Where(x => x.FkEntidadFed == inmueble.circuito)
                                          .Select(x => new SelectListItem
                                          {
                                              Text = x.Descripcion,
                                              Value = x.Id.ToString()
                                          })
                                          .OrderBy(t => t.Text)
                                          .ToList();

            return inmueble;
        }

        public bool ExisteSerie(string serie)
        {
            var busqueda = context.InventarioSHARP
                                  .Where(x => x.fcSerieImpresora.Equals(serie))
                                  .FirstOrDefault();

            return busqueda != null;
        }

        public IQueryable<object> ListaImpresoras(string searchString)
        {
            IQueryable<object> lista;
            if (searchString == null)
            {
                lista = context.InventarioSHARP
                                   .Select(t => new
                                   {
                                       id = t.pkImpresora,
                                       marca = t.fcMcanufacturer,
                                       modelo = t.fcModeloImpresora,
                                       serie = t.fcSerieImpresora,
                                       idInmueble = t.fcIDInmueble,
                                       organo = t.fcOrgano,
                                       inmueble = t.fcInmueble
                                   })
                                   .Take(30)
                                   .AsQueryable();
            }
            else
            {
                lista = context.InventarioSHARP
                                   .Where(x => x.fcSerieImpresora.Contains(searchString.Trim()))
                                   .Select(t => new
                                   {
                                       id = t.pkImpresora,
                                       marca = t.fcMcanufacturer,
                                       modelo = t.fcModeloImpresora,
                                       serie = t.fcSerieImpresora,
                                       idInmueble = t.fcIDInmueble,
                                       organo = t.fcOrgano,
                                       inmueble = t.fcInmueble
                                   })
                                   .Take(30)
                                   .AsQueryable();
            }

            return lista;
        }

        public object BusquedaSerieImpresora(string serie)
        {
            return context.InventarioSHARP
                          .Where(x => x.fcSerieImpresora == serie)
                          .Select(e => new
                          {
                              id = e.pkImpresora,
                              marca = e.fcMcanufacturer,
                              modelo = e.fcModeloImpresora,
                              serie = e.fcSerieImpresora,
                              idInmueble = e.fcIDInmueble,
                              organo = e.fcOrgano,
                              inmueble = e.fcInmueble,
                              domicilio = e.fcDomicilio,
                              ciudad = e.fcCiudad,
                              estado = e.fcEstado,
                              listaReubicaciones = context.InventarioSHARPReubicacion
                                                          .Where(x => x.fkInventarioSharp == e.pkImpresora)
                                                          .ToList(),
                              reporte = e.fcReporte
                          })
                          .FirstOrDefault();
        }

        public int ReubicacionInventarioSharp(InventarioSharpReubicarPost reubicarPost, string usuario)
        {
            InventarioSHARPReubicacion reubicacion = new InventarioSHARPReubicacion()
            {
                fkInventarioSharp = reubicarPost.FkInventario,
                fdReubicacion = DateTime.Now,
                fdRegistroGuardado = DateTime.Now,
                fcUsuarioRegistroGuardado = usuario,
                fcIDInmueble = reubicarPost.IdInmueble.ToString(),
                fcCiudad = context.ddMunicipio.Where(x => x.Id == reubicarPost.IdCiudad)
                                              .Select(x => x.Descripcion)
                                              .FirstOrDefault(),
                fcOrgano = reubicarPost.Organo,
                fcEstado = context.CTEstadoRep.Where(x => x.fiCircuito == reubicarPost.Circuito)
                                              .Select(x => x.fcNombre)
                                              .FirstOrDefault(),
                fcReporte = reubicarPost.Reporte
            };
            context.InventarioSHARPReubicacion.Add(reubicacion);
            context.SaveChanges();
            return reubicacion.pkInventarioReubicacion;
        }

        public int InsertResguardoReubicacion(int pkInventarioReubicacion, string nombreArchivo, string usuario, string guidArchivo)
        {
            try
            {
                InventarioSHARPReubicacion reubicacion = context.InventarioSHARPReubicacion
                                                                .Where(x => x.pkInventarioReubicacion == pkInventarioReubicacion)
                                                                .FirstOrDefault();

                reubicacion.fdResguardo = DateTime.Now;
                reubicacion.fcArchivoGuidResguardo = guidArchivo;
                reubicacion.fcArchivoNombreOrigResguardo = nombreArchivo;
                reubicacion.fcResguardoUsuario = usuario;

                context.InventarioSHARPReubicacion.Update(reubicacion);
                context.SaveChanges();

                return reubicacion.pkInventarioReubicacion;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int InsertReubicacion(int pkInventarioReubicacion, string nombreArchivo, string usuario, string guidArchivo)
        {
            try
            {
                InventarioSHARPReubicacion reubicacion = context.InventarioSHARPReubicacion
                                                                .Where(x => x.pkInventarioReubicacion == pkInventarioReubicacion)
                                                                .FirstOrDefault();

                reubicacion.fdReubicacion = DateTime.Now;
                reubicacion.fcArchivoGuidReubicacion = guidArchivo;
                reubicacion.fcArchivoNombreOrigReubicacion = nombreArchivo;
                reubicacion.fcReubicacionUsuario = usuario;

                context.InventarioSHARPReubicacion.Update(reubicacion);
                context.SaveChanges();

                return reubicacion.pkInventarioReubicacion;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public InventarioSharpEditAdmin EditAdminSharpId(int id)
        {
            var r = context.InventarioSHARP
                           .Where(x => x.pkImpresora == id)
                           .Select(x => new InventarioSharpEditAdmin()
                           {
                               pkImpresora = x.pkImpresora,
                               Marca = x.fcMcanufacturer,
                               Modelo = x.fcModeloImpresora,
                               Serie = x.fcSerieImpresora,
                               idInmueble = x.fcIDInmueble,
                               Organo = x.fcOrgano,
                               Inmueble = x.fcInmueble,
                               Domicilio = x.fcDomicilio,
                               Estado = x.fcEstado,
                               Ciudad = x.fcCiudad,
                               ArchivoGuid = x.fcArchivoGuid,
                               ContadorInicial = x.fnContadorInicial,
                               Observaciones = x.fcObservaciones,
                               RegistroResguardo = x.fdRegistroResguardo,
                               UsuarioRegistroResguardo = x.fcUsuarioRegistroResguardo,
                               ListaReubicaciones = context.InventarioSHARPReubicacion
                                                         .Where(q => q.fkInventarioSharp == x.pkImpresora)
                                                         .ToList(),
                               ListaContadorSharp = context.ContadorSHARP
                                                         .Where(q => q.fkImpresora == x.pkImpresora)
                                                         .OrderBy(q => q.fdContador)
                                                         .ToList(),
                               ListaContadorAdministracion = context.ContadorAdministracion
                                                         .Where(q => q.fkImpresora == x.pkImpresora)
                                                         .OrderBy(q => q.fdContador)
                                                         .ToList(),
                               ListaEstados = (from d in context.CTEstadoRep
                                               select new SelectListItem()
                                               {
                                                   Text = d.fcNombre,
                                                   Value = d.pkCTEstadoRep.ToString(),
                                                   Selected = x.fcEstado.ToUpper() == d.fcNombre.ToUpper()
                                               })
                                               .OrderBy(w => w.Text)
                                               .ToList(),
                               ListaCiudades = (from inm in context.InmuebleIDTEL
                                                join est in context.CTEstadoRep on inm.fnCircuito equals est.fiCircuito
                                                join ciu in context.ddMunicipio on est.fiCircuito equals ciu.FkEntidadFed
                                                where inm.fnIDTEL.ToString() == x.fcIDInmueble
                                                select new SelectListItem()
                                                {
                                                    Text = ciu.Descripcion,
                                                    Value = ciu.Id.ToString(),
                                                    Selected = ciu.Descripcion.ToUpper() == x.fcCiudad.ToUpper()
                                                })
                                                .OrderBy(w => w.Text)
                                                .ToList(),
                               ListaMarcas = (from m in context.MarcaCJF
                                              where m.Servicio == 2
                                              select new SelectListItem()
                                              {
                                                  Text = m.Nombre,
                                                  Value = m.Id.ToString(),
                                                  Selected = m.Nombre.ToUpper() == x.fcMcanufacturer.ToUpper()
                                              })
                                            .ToList()
                           })
                           .FirstOrDefault();

            return r;
        }

        public int quitarContadorAdministracion(int id)
        {
            try
            {
                var contador = context.ContadorAdministracion.Where(x => x.pkContadorAdmin == id).FirstOrDefault();
                if (contador != null)
                {
                    context.ContadorAdministracion.Remove(contador);
                }
                return context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int quitarContadorSharp(int id)
        {
            try
            {
                var contador = context.ContadorSHARP.Where(x => x.pkContadores == id).FirstOrDefault();
                if (contador != null)
                {
                    context.ContadorSHARP.Remove(contador);
                }
                return context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public ContadorSHARP buscarContadorSharp(int id)
        {
            return context.ContadorSHARP
                          .Where(x => x.pkContadores == id)
                          .FirstOrDefault();
        }

        public ContadorAdministracion buscarContadorAdministracion(int id)
        {
            return context.ContadorAdministracion
                          .Where(x => x.pkContadorAdmin == id)
                          .FirstOrDefault();
        }

        public InventarioSHARP buscarResguardo(int id)
        {
            return context.InventarioSHARP
                          .Where(x => x.pkImpresora == id)
                          .FirstOrDefault();
        }

        public int actualizarInventarioSharpResguardo(int id)
        {
            try
            {
                var inventario = context.InventarioSHARP.Where(x => x.pkImpresora == id).FirstOrDefault();
                if (inventario != null)
                {
                    inventario.fdRegistroResguardo = null;
                    inventario.fcUsuarioRegistroResguardo = null;
                    inventario.fcObservaciones = null;
                    inventario.fcArchivoGuid = null;
                    inventario.fcArchivoNombreOrig = null;
                    inventario.fdAltaEquipo = null;
                    inventario.fnContadorInicial = null;
                    context.InventarioSHARP.Update(inventario);
                    return context.SaveChanges();
                }
                return 0;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public InventarioSHARPReubicacion BuscarInventarioSharpReubicacion(int id)
        {
            try
            {
                return context.InventarioSHARPReubicacion
                              .Where(x => x.pkInventarioReubicacion == id)
                              .FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public int actualizarInventarioReubicacionSharpResguardo(int id)
        {
            try
            {
                var inventario = context.InventarioSHARPReubicacion
                                        .Where(x => x.pkInventarioReubicacion == id).FirstOrDefault();
                if (inventario != null)
                {
                    inventario.fcArchivoGuidResguardo = null;
                    inventario.fcArchivoNombreOrigResguardo = null;
                    inventario.fdResguardo = null;
                    inventario.fcResguardoUsuario = null;
                    context.InventarioSHARPReubicacion.Update(inventario);
                    return context.SaveChanges();
                }
                return 0;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int actualizarInventarioReubicacionSharpReub(int id)
        {
            try
            {
                var inventario = context.InventarioSHARPReubicacion
                                        .Where(x => x.pkInventarioReubicacion == id).FirstOrDefault();
                if (inventario != null)
                {
                    inventario.fcArchivoGuidReubicacion = null;
                    inventario.fcArchivoNombreOrigReubicacion = null;
                    inventario.fdReubicacion = null;
                    inventario.fcReubicacionUsuario = null;
                    context.InventarioSHARPReubicacion.Update(inventario);
                    return context.SaveChanges();
                }
                return 0;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public object consultaquery(DateTime fechaI, DateTime fechaF)
        {
            string query = @"SELECT pkImpresora, Replace(Replace(fcStatus,CHAR(10),''),CHAR(13),'') as fcStatus, 
                            Replace(Replace(fcFolio,CHAR(10),''),CHAR(13),'') as fcFolio, 
                            Replace(Replace(fcMcanufacturer,CHAR(10),''),CHAR(13),'') as fcMcanufacturer, 
                            Replace(Replace(fcIPAddress,CHAR(10),''),CHAR(13),'') as fcIPAddress, fiContador, 
                            Replace(Replace(fcDetalle,CHAR(10),''),CHAR(13),'') as fcDetalle, fcModeloImpresora, 
                            Replace(Replace(fcSerieImpresora,CHAR(10),''),CHAR(13),'') as fcSerieImpresora, 
                            Replace(Replace(fcDescrpcionAccesorio1,CHAR(10),''),CHAR(13),'') as fcDescrpcionAccesorio1, 
                            Replace(Replace(fcModeloAccesorio1,CHAR(10),''),CHAR(13),'') as fcModeloAccesorio1, 
                            Replace(Replace(fcSerieAccesorio1,CHAR(10),''),CHAR(13),'') as fcSerieAccesorio1, 
                            Replace(Replace(fcDescrpcionAccesorio2,CHAR(10),''),CHAR(13),'') as fcDescrpcionAccesorio2, 
                            Replace(Replace(fcModeloAccesorio2,CHAR(10),''),CHAR(13),'') as fcModeloAccesorio2, 
                            Replace(Replace(fcSerieAccesorio2,CHAR(10),''),CHAR(13),'') as fcSerieAccesorio2, 
                            Replace(Replace(fcDescrpcionAccesorio3,CHAR(10),''),CHAR(13),'') as fcDescrpcionAccesorio3, 
                            Replace(Replace(fcModeloAccesorio3,CHAR(10),''),CHAR(13),'') as fcModeloAccesorio3, 
                            Replace(Replace(fcSerieAccesorio3,CHAR(10),''),CHAR(13),'') as fcSerieAccesorio3, 
                            Replace(Replace(fcDescrpcionAccesorio4,CHAR(10),''),CHAR(13),'') as fcDescrpcionAccesorio4, 
                            Replace(Replace(fcModeloAccesorio4,CHAR(10),''),CHAR(13),'') as fcModeloAccesorio4, 
                            Replace(Replace(fcSerieAccesorio4,CHAR(10),''),CHAR(13),'') as fcSerieAccesorio4, 
                            Replace(Replace(fcUbicacionDetalle,CHAR(10),''),CHAR(13),'') as fcUbicacionDetalle, dtFechaAsignacion, 
                            Replace(Replace(fcIDInmueble,CHAR(10),''),CHAR(13),'') as fcIDInmueble, 
                            Replace(Replace(fcOrgano,CHAR(10),''),CHAR(13),'') as fcOrgano, 
                            Replace(Replace(fcInmueble,CHAR(10),''),CHAR(13),'') as fcInmueble, 
                            Replace(Replace(fcDomicilio,CHAR(10),''),CHAR(13),'') as fcDomicilio, 
                            Replace(Replace(fcTelefono,CHAR(10),''),CHAR(13),'') as fcTelefono, Replace(Replace(fcCiudad,CHAR(10),''),CHAR(13),'') as fcCiudad, 
                            Replace(Replace(fcEstado,CHAR(10),''),CHAR(13),'') as fcEstado, 
                            Replace(Replace(fcContactoCJF,CHAR(10),''),CHAR(13),'') as fcContactoCJF, Replace(Replace(fcCargoCJF,CHAR(10),''),CHAR(13),'') as fcCargoCJF, 
                            Replace(Replace(fcContactoEmailCJF,CHAR(10),''),CHAR(13),'') as fcContactoEmailCJF, 
                            Replace(Replace(fcExpedienteCJF,CHAR(10),''),CHAR(13),'') as fcExpedienteCJF, 
                            Replace(Replace(fcResguardanteCJF,CHAR(10),''),CHAR(13),'') as fcResguardanteCJF, fiResguardoSharpCorrecto, fdRegistroResguardo, 
                            Replace(Replace(fcUsuarioRegistroResguardo,CHAR(10),''),CHAR(13),'') as fcUsuarioRegistroResguardo, 
                            Replace(Replace(fcObservaciones,CHAR(10),''),CHAR(13),'') as fcObservaciones,fdAltaEquipo, fnContadorInicial,";

            //string meses = String.Format(@"(select top 1 c.fnContadorMono from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionMono_{1}_{2},
            //                 (select top 1 c.fnContadorColor from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionColor_{1}_{2},
            //                 (select top 1 c.fnContadorDuplex from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionDuplex_{1}_{2},",
            //                 fechaI.ToString("yyyy-01-MM"),
            //                 fechaI.ToString("MMMM"), 
            //                 fechaI.ToString("yyyy"));
            string meses = string.Empty;

            while (fechaI <= fechaF)
            {
                meses += String.Format(@"(select top 1 c.fnContadorMono from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionMono_{1}_{2},
                             (select top 1 c.fnContadorColor from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionColor_{1}_{2},
                             (select top 1 c.fnContadorDuplex from ContadorAdministracion c where c.fkImpresora=inv.pkImpresora and c.fdContador='{0}') as adminstracionDuplex_{1}_{2},",
                             fechaI.ToString("yyyy-01-MM"),
                             fechaI.ToString("MMMM"),
                             fechaI.ToString("yyyy"));
            }

            meses = meses.Remove(meses.Length - 1, 1);
            query = query + meses + " FROM InventarioSHARP inv";

            return context.InventarioSHARP.FromSql(query).ToList();
        }
    }
}