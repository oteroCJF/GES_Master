using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public class AdministradorRepository : IAdministradorRepository
    {
        private readonly BD_HerramientasDGSGContext context;
        private readonly IPlantillaRepository plantillaRepository;

        public AdministradorRepository(BD_HerramientasDGSGContext context,IPlantillaRepository plantilla)
        {
            this.context = context;
            this.plantillaRepository = plantilla;
        }

        public IQueryable<ResguardoTelefoniaEF> GetResguardosTelefoniaCJF(string[] numId, string[] numExpB,
                                string[] emeiB,
                                string[] numeroF)
        {
            var query = (from resguardo in context.ResguardoTelefoniaCJF
                         join ri in context.ResgInvTelefoniaCJF on resguardo.Id equals ri.FkResguardo
                         join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                         join marca in context.MarcaCJF on inventario.FkMarca equals marca.Id
                         join modelo in context.ModeloCJF on inventario.FkModelo equals modelo.Id
                         join docAlta in context.ResguardoTelefoniaArchivosCJF on resguardo.Id equals docAlta.FkResguardo into g
                         from r in g.DefaultIfEmpty()
                         join docBaja in context.ResguardoTelefoniaBajaArch on resguardo.Id equals docBaja.fkResgTelBaja into c
                         from rBaja in c.DefaultIfEmpty()
                         where inventario.Tipo == 1
                         //where resguardo.NumeroExpediente.Contains(x => numExpB.Contains(x))
                         select new ResguardoTelefoniaEF
                         {
                             Id = resguardo.Id,
                             Perfil = resguardo.Perfil,
                             Clave = resguardo.Clave,
                             NombreInmueble = resguardo.NombreInmueble,
                             DireccionInmueble = resguardo.DireccionInmueble,
                             Puesto = resguardo.Puesto,
                             NumeroExpediente = resguardo.NumeroExpediente,
                             NombreCompleto = resguardo.NombreCompleto,
                             Adscripcion = resguardo.Adscripcion,
                             MDM = resguardo.MDM,
                             Implementacion = resguardo.Implementacion,
                             FechaResguardo = resguardo.FechaResguardo,
                             FechaBaja = resguardo.FechaBaja,
                             FechaCarga = resguardo.FechaCarga,
                             CambioSIM = resguardo.CambioSIM,
                             GuidArchivo = resguardo.GuidValidacion,
                             IMEI = resguardo.IMEI,
                             NumeroLinea = resguardo.NumeroDeLinea,
                             docAlta = r.Guid,
                             docBaja = rBaja.fcGuidValidacion
                             //Inventario = GetInventarioTelefonia(resguardo.Id)
                         })
                         .Where(x => numExpB.Contains(x.NumeroExpediente) 
                                || emeiB.Contains(x.IMEI) 
                                || numeroF.Contains(x.NumeroLinea) 
                                || numId.Contains(x.Id.ToString()))
                         .Take(100);
            //var query = from i in context.InventarioTelefoniaCJF
            //return context.InventarioTelefoniaCJF.AsNoTracking().ToListAsync();
            return query;
        }
        public ICollection<InventarioTelefoniaEF> GetInventarioTelefonia(int id)
        {
            var query = (from ri in context.ResgInvTelefoniaCJF
                         join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                         join marca in context.MarcaCJF on inventario.FkMarca equals marca.Id
                         join modelo in context.ModeloCJF on inventario.FkModelo equals modelo.Id
                         where inventario.FechaFinVigencia >= DateTime.Now
                         where inventario.FechaInicioVigencia <= DateTime.Now
                         where ri.FkResguardo == id
                         select new InventarioTelefoniaEF
                         {
                             Marca = marca.Nombre,
                             Modelo = modelo.Nombre,
                             TipoNombre = inventario.TipoNombre,
                             IMEI = inventario.IMEI,
                             SIM = inventario.SIM,
                             NumeroDeLinea = inventario.NumeroDeLinea
                         });
            return query.ToList();
        }
        /// <summary>
        /// Obtener marcas
        /// </summary>
        /// <returns>Lista con marcas</returns>
        public IQueryable<MarcaEF> GetMarcas()
        {
            var query = (from marca in context.MarcaCJF
                         where marca.Nombre != "NA"
                         select new MarcaEF
                         {
                             Id = marca.Id,
                             Nombre = marca.Nombre
                         });
            return query;
        }

        /// <summary>
        /// Modelos por marca
        /// </summary>
        /// <param name="id">id de marca</param>
        /// <returns>Lista de marcas</returns>
        public IQueryable<ModeloEF> GetModelosPorMarca(int id)
        {
            var query = (from marca in context.MarcaCJF
                         join modelo in context.ModeloCJF on marca.Id equals modelo.FkMarca
                         where marca.Nombre != "NA" && modelo.Nombre != "NA" && modelo.FkMarca == id
                         select new ModeloEF
                         {
                             Id = modelo.Id,
                             Nombre = modelo.Nombre
                         });
            return query;
        }

        public IQueryable<PerfilEF> GetPerfiles()
        {
            var query = (from perfil in context.PerfilCJF
                         where perfil.FkContrato == 1
                         select new PerfilEF
                         {
                             Id = perfil.Id,
                             Nombre = perfil.Nombre
                         });
            return query;
        }

        public IQueryable<Proyecto> GetProyectos()
        {
            var query = (from perfil in context.Proyecto                         
                         select perfil);
            return query;
        }


        public InmuebleEF GetInfoInmueble(string clave)
        {
            var query = (from inm in context.InmueblesCJF
                         where inm.Clave == clave
                         select new InmuebleEF
                         {
                             Id = inm.Id,
                             Clave = inm.Clave,
                             Nombre = inm.Nombre,
                             Direccion = inm.Direccion
                         });

            return query.FirstOrDefault();
        }

        public IQueryable<ImeiFilterEF> FilterImei(string imei)
        {
            var query = (from inventario in context.InventarioTelefoniaCJF
                         where inventario.IMEI.StartsWith(imei)
                         select new ImeiFilterEF
                         {
                             Id = inventario.Id,
                             IMEI = inventario.IMEI
                         }).Take(10);
            return query;
        }

        public bool inventarioExiste(string imei)
        {
            var query = (from inventario in context.InventarioTelefoniaCJF
                         where inventario.IMEI.StartsWith(imei)
                         select new ImeiFilterEF
                         {
                             Id = inventario.Id,
                             IMEI = inventario.IMEI
                         });
            return query.Count() > 0;
        }

        public int agregarInventario(InventarioTelefoniaCJF inventario)
        {
            context.InventarioTelefoniaCJF.Add(inventario);
            return context.SaveChanges();
        }


        public int modificarInventario(InventarioTelefoniaCJF inventario)
        {
            if (!IMEIconResguardoActivoBAJA(inventario.IMEI))
            {
                InventarioTelefoniaCJF inv = context.InventarioTelefoniaCJF.FirstOrDefault(x => x.IMEI == inventario.IMEI);
                              
                inv.NumeroDeLinea = inventario.NumeroDeLinea;
                inv.SIM = inventario.SIM;

                context.InventarioTelefoniaCJF.Update(inv);

                return context.SaveChanges();
            }
            else
                throw new Exception("Equipo con resguardo activo");
        }

        #region RESGUARDOS
        /// <summary>
        /// buscar numero de empleado en la tabla de resguardos
        /// </summary>
        /// <param name="numExpediente">número de expediente</param>
        /// <returns>true si tiene resguardo</returns>
        public bool EmpleadoConResguardoActivo(string numExpediente)
        {
            var query = from r in context.ResguardoTelefoniaCJF
                        join ri in context.ResgInvTelefoniaCJF on r.Id equals ri.FkResguardo
                        join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                        where r.NumeroExpediente == numExpediente
                        where r.FechaBaja == null
                        select new
                        {
                            id = r.Id
                        };

            return query.Count() > 0;
        }

        public bool NumeroCelularConResguardoActivo(string numeroDeLinea)
        {
            var query = from r in context.ResguardoTelefoniaCJF
                        join ri in context.ResgInvTelefoniaCJF on r.Id equals ri.FkResguardo
                        join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                        where r.NumeroDeLinea == numeroDeLinea
                        where r.FechaBaja == null
                        select new
                        {
                            id = r.Id
                        };

            return query.Count() > 0;
        }

        public bool IMEIconResguardoActivo(string IMEI)
        {
            var query = from r in context.ResguardoTelefoniaCJF
                        join ri in context.ResgInvTelefoniaCJF on r.Id equals ri.FkResguardo
                        join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                        where inventario.FechaFinVigencia >= DateTime.Now
                        where inventario.FechaInicioVigencia <= DateTime.Now
                        where r.IMEI == IMEI
                        where r.FechaBaja == null
                        select new
                        {
                            inventario.Id
                        };

            return query.Count() > 0;
        }

        public bool IMEIconResguardoActivoBAJA(string IMEI)
        {
            var query = from r in context.ResguardoTelefoniaCJF
                        join ri in context.ResgInvTelefoniaCJF on r.Id equals ri.FkResguardo
                        join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                        where inventario.FechaFinVigencia >= DateTime.Now
                        where inventario.FechaInicioVigencia <= DateTime.Now
                        where inventario.IMEI == IMEI
                        where r.FechaBaja == null
                        select new
                        {
                            inventario.Id
                        };

            return query.Count() > 0;
        }

        public bool ExisteIMEI(string IMEI)
        {
            var query = from inventario in context.InventarioTelefoniaCJF
                        where inventario.FechaFinVigencia >= DateTime.Now
                        where inventario.FechaInicioVigencia <= DateTime.Now
                        where inventario.IMEI == IMEI
                        select new
                        {
                            inventario.Id
                        };

            return query.Count() > 0;
        }

        public int BajaResguardo(int id)
        {
            ResguardoTelefoniaCJF r = context.ResguardoTelefoniaCJF.Single(x => x.Id == id);

            r.FechaBaja = DateTime.Now;
            
            context.Update(r);
            return context.SaveChanges();
        }

        public InventarioTelefoniaEF InventarioImeiInformacion(string imei)
        {
            return (from inventario in context.InventarioTelefoniaCJF
                    join marca in context.MarcaCJF on inventario.FkMarca equals marca.Id
                    join modelo in context.ModeloCJF on inventario.FkModelo equals modelo.Id
                    where inventario.IMEI.Equals(imei)
                    select new InventarioTelefoniaEF
                    {
                        Id = inventario.Id,
                        Marca = marca.Nombre,
                        Modelo = modelo.Nombre,
                        TipoNombre = inventario.TipoNombre,
                        IMEI = inventario.IMEI,
                        SIM = inventario.SIM,
                        NumeroDeLinea = inventario.NumeroDeLinea
                    })
                    .FirstOrDefault();
        }

        public string AgregarResguardo(InventarioTelefoniaEF inv,
            EmpleadoPlantilla empleado, InmuebleEF inmueble, int perfil, string reporte,
            int proyecto, DateTime fechaInicioPago, string contactoAlt)
        {
            //if (!EmpleadoConResguardoActivo(empleado.exp.ToString()))
            //{
                if (!IMEIconResguardoActivo(inv.IMEI))
                {
                    if (!NumeroCelularConResguardoActivo(inv.NumeroDeLinea))
                    {
                        PerfilEF p = context.PerfilCJF
                                            .Where(i => i.Id == perfil)
                                            .Select(x => new PerfilEF
                                            {
                                                Id = x.Id,
                                                Nombre = x.Nombre
                                            })
                                            .FirstOrDefault();
                        //Puesto
                        PuestoCJF puesto = context.PuestoCJF
                                                  .Where(x => x.Puesto == empleado.nom_puesto)
                                                  .FirstOrDefault();
                        if (puesto == null)//puesto no existe en catalogo, agregar
                        {
                            PuestoCJF pNuevo = new PuestoCJF()
                            {
                                Puesto = empleado.nom_puesto,
                                FechaInicioVigencia = DateTime.Now,
                                FechaFinVigencia = DateTime.Now.AddYears(50)
                            };
                            context.PuestoCJF.Add(pNuevo);
                            context.SaveChanges();

                            puesto = new PuestoCJF()
                            {
                                Id = pNuevo.Id,
                                Puesto = pNuevo.Puesto
                            };
                        }

                        //inventario
                        InventarioTelefoniaCJF inventarioTelefonia = context.InventarioTelefoniaCJF
                                                                            .Where(x => x.IMEI == inv.IMEI)
                                                                            .FirstOrDefault();

                        InventarioTelefoniaCJF pila = context.InventarioTelefoniaCJF
                                                        .Where(x => x.TipoNombre == "Pila")
                                                        .FirstOrDefault();

                        InventarioTelefoniaCJF cable = context.InventarioTelefoniaCJF
                                                        .Where(x => x.TipoNombre == "Cable USB")
                                                        .FirstOrDefault();

                        InventarioTelefoniaCJF cargador = context.InventarioTelefoniaCJF
                                                        .Where(x => x.TipoNombre == "Cargador")
                                                        .FirstOrDefault();

                        //transaccion
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            try
                            {
                                ResguardoTelefoniaCJF resguardo = new ResguardoTelefoniaCJF()
                                {
                                    FkPerfil = p.Id,
                                    Perfil = p.Nombre,
                                    FkInmueble = inmueble.Id,
                                    Clave = inmueble.Clave,
                                    NombreInmueble = inmueble.Nombre,
                                    DireccionInmueble = inmueble.Direccion,
                                    FkPuesto = puesto.Id,
                                    Puesto = puesto.Puesto,
                                    NumeroExpediente = empleado.exp.ToString(),
                                    NombreCompleto = empleado.nombre + " " + empleado.paterno + " " + empleado.materno,
                                    Adscripcion = empleado.adscripcion,
                                    FkInventario = inv.Id,
                                    FkMarca = inventarioTelefonia.FkMarca,
                                    Marca = inv.Marca,
                                    FkModelo = inventarioTelefonia.FkModelo,
                                    Modelo = inv.Modelo,
                                    IMEI = inv.IMEI,
                                    SIM = inv.SIM,
                                    NumeroDeLinea = inv.NumeroDeLinea,
                                    Implementacion = false,
                                    FechaCarga = DateTime.Now,
                                    fcReporte = reporte,
                                    FkProyecto = proyecto,
                                    fdInicioPago = fechaInicioPago,
                                    fcContactoAlterno = contactoAlt
                                };
                                context.ResguardoTelefoniaCJF.Add(resguardo);
                                context.SaveChanges();

                                ResgInvTelefoniaCJF resgInv = new ResgInvTelefoniaCJF()
                                {
                                    FkResguardo = resguardo.Id,
                                    FkInventario = inventarioTelefonia.Id,
                                    FechaInicioVigencia = DateTime.Now,
                                    FechaFinVigencia = DateTime.Now.AddYears(50)
                                };

                                context.ResgInvTelefoniaCJF.Add(resgInv);
                                context.SaveChanges();

                                //agregar pila al resguardo
                                if (pila == null) throw new Exception("pila no encontrada");

                                ResgInvTelefoniaCJF resgInvPila = new ResgInvTelefoniaCJF()
                                {
                                    FkResguardo = resguardo.Id,
                                    FkInventario = pila.Id,
                                    FechaInicioVigencia = DateTime.Now,
                                    FechaFinVigencia = DateTime.Now.AddYears(50)
                                };

                                context.ResgInvTelefoniaCJF.Add(resgInvPila);
                                context.SaveChanges();

                                //agregar cable usb
                                if (cable == null) throw new Exception("cable usb no encontrada");
                                ResgInvTelefoniaCJF resgInvCable = new ResgInvTelefoniaCJF()
                                {
                                    FkResguardo = resguardo.Id,
                                    FkInventario = cable.Id,
                                    FechaInicioVigencia = DateTime.Now,
                                    FechaFinVigencia = DateTime.Now.AddYears(50)
                                };

                                context.ResgInvTelefoniaCJF.Add(resgInvCable);
                                context.SaveChanges();

                                //cargador
                                if (cargador == null) throw new Exception("cargador no encontrado");
                                ResgInvTelefoniaCJF resgInvCargador = new ResgInvTelefoniaCJF()
                                {
                                    FkResguardo = resguardo.Id,
                                    FkInventario = cargador.Id,
                                    FechaInicioVigencia = DateTime.Now,
                                    FechaFinVigencia = DateTime.Now.AddYears(50)
                                };

                                context.ResgInvTelefoniaCJF.Add(resgInvCargador);
                                context.SaveChanges();

                                transaction.Commit();

                                return resguardo.Id.ToString();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw new Exception(ex.Message);
                            }
                        }
                    }
                    else
                        throw new Exception("Numero celular con resguardo activo");
                }
                else
                    throw new Exception("Equipo con resguardo activo");
            //}
            //else
            //    throw new Exception("Empleado con resguardo activo");
        }
        public bool BajaResguardo(int id, int motivo,string reporte)
        {
            ResguardoTelefoniaCJF resguardo = context.ResguardoTelefoniaCJF
                                                         .FirstOrDefault(x => x.Id == id);
            if (resguardo != null)
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        resguardo.FechaBaja = DateTime.Now;
                        resguardo.pkCTMotivoBaja = motivo;
                        context.ResguardoTelefoniaCJF.Update(resguardo);
                        context.SaveChanges();

                        Guid guid = Guid.NewGuid();

                        ResguardoTelefoniaBaja baja = new ResguardoTelefoniaBaja()
                        {
                            //fdResguardo = DateTime.Now,
                            fkResgTelefonia = resguardo.Id,
                            fcReporte = reporte,
                            fcGuidValidacion =guid.ToString()
                        };
                        context.ResguardoTelefoniaBaja.Add(baja);
                        context.SaveChanges();

                        transaction.Commit();

                        return true;
                    }
                    catch (Exception e)
                    {
                        transaction.Rollback();
                        throw new Exception(e.Message);
                    }
                }
            }
            else
            {
                throw new Exception("resguardo no existe");
            }
        }
        public IQueryable<CTMotivoBaja> ObtenerMotivosBajas()
        {
            return from m in context.CTMotivoBaja
                   select new CTMotivoBaja
                   {
                       fcNombre = m.fcNombre,
                       pkMotivo = m.pkMotivo
                   };
        }
        public ResguardoInfoBajaTelefoniaEF infoBajaId(int id)
        {
            var resg = (from resguardo in context.ResguardoTelefoniaCJF
                        where resguardo.Id.Equals(id)
                        select new ResguardoInfoBajaTelefoniaEF
                        {
                            Id = resguardo.Id,
                            Perfil = resguardo.Perfil,
                            NombreCompleto = resguardo.NombreCompleto,
                            NombreInmueble = resguardo.NombreInmueble,
                            FechaResguardo = resguardo.FechaResguardo,
                            IMEI = resguardo.IMEI,
                            NumeroExpediente = resguardo.NumeroExpediente,
                            NumeroLinea = resguardo.NumeroDeLinea,
                            Puesto = resguardo.Puesto,
                            FechaBaja = resguardo.FechaBaja
                        })
                        .FirstOrDefault();

            if (resg == null) throw new Exception("resguardo no existe");
            //if (resg.FechaResguardo == null) throw new Exception("resguardo no esta firmado");
            if (resg.FechaBaja != null) throw new Exception("resguardo ya esta marcado como baja");

            return resg;
        }
        public ResguardoInfoCambioTelefoniaEF infoCambioTelefonia(int id)
        {
            var resg = (from resguardo in context.ResguardoTelefoniaCJF
                        where resguardo.Id.Equals(id)
                        select new ResguardoInfoCambioTelefoniaEF
                        {
                            Id = resguardo.Id,
                            FkPerfil = resguardo.FkPerfil,
                            Perfil = resguardo.Perfil,
                            FkInmueble = resguardo.FkInmueble,
                            Clave = resguardo.Clave,
                            NombreInmueble = resguardo.NombreInmueble,
                            DireccionInmueble = resguardo.DireccionInmueble,
                            FkPuesto = resguardo.FkPuesto,
                            Puesto = resguardo.Puesto,
                            NumeroExpediente = resguardo.NumeroExpediente,
                            NombreCompleto = resguardo.NombreCompleto,
                            Adscripcion = resguardo.Adscripcion,
                            Marca = resguardo.Marca,
                            Modelo = resguardo.Modelo,
                            Imei = resguardo.IMEI,
                            Sim = resguardo.SIM,
                            NumeroDeLinea = resguardo.NumeroDeLinea,
                            fcReporte = resguardo.fcReporte,
                            FechaCarga = resguardo.FechaCarga,
                            FechaResguardo = resguardo.FechaResguardo,
                            FechaBaja=resguardo.FechaBaja
                        })
             .FirstOrDefault();

            if (resg == null) throw new Exception("resguardo no existe");
            if (resg.FechaResguardo != null) throw new Exception("resguardo firmado");
            if (resg.FechaBaja != null) throw new Exception("resguardo baja");

            return resg;
        }
        public string ActualizarResg(bool cambioPerfil,
                                     int? selectPerfil,
                                     bool cambioEmpleado,
                                     bool cambioInmueble,
                                     ResguardoInfoCambioTelefoniaEF rCambio, 
                                     InmuebleEF inmueble,
                                     EmpleadoPlantilla empleado)
        {
            //obtener resguardo
            ResguardoTelefoniaCJF r = context.ResguardoTelefoniaCJF.FirstOrDefault(x => x.Id == rCambio.Id);

            if (r == null) throw new Exception("resguardo no existe");
            if (r.FechaResguardo != null) throw new Exception("resguardo firmado");
            if (r.FechaBaja != null) throw new Exception("resguardo de baja");

            //cambio de perfil
            if (cambioPerfil)
            {
                PerfilCJF perfil = context.PerfilCJF.FirstOrDefault(x => x.Id == selectPerfil);
                if (perfil == null) throw new Exception("Perfil no existe");

                r.FkPerfil = perfil.Id;
                r.Perfil = perfil.Nombre;
            }

            //cambio de inmueble
            if (cambioInmueble)
            {
                InmueblesCJF cInmueble = context.InmueblesCJF.FirstOrDefault(x => x.Id == inmueble.Id);
                if (cInmueble == null) throw new Exception("Inmueble no existe");

                r.Clave = cInmueble.Clave;
                r.FkInmueble = cInmueble.Id;
                r.NombreInmueble = cInmueble.Nombre;
                r.DireccionInmueble = cInmueble.Direccion;
            }

            //cambio de empleado
            if (cambioEmpleado)
            {
                EmpleadoPlantilla e = plantillaRepository.EmpleadoPorNumExpediente(empleado.exp.ToString());
                if (e == null) throw new Exception("Empleado no existe");

                r.NombreCompleto = e.nombre + " " + e.paterno + " " + e.materno;
                r.Adscripcion = e.adscripcion;
                r.NumeroExpediente = e.exp.ToString();
                //Puesto
                PuestoCJF puesto = context.PuestoCJF
                                          .Where(x => x.Puesto == e.nom_puesto)
                                          .FirstOrDefault();
                if (puesto == null)//puesto no existe en catalogo, agregar
                {
                    PuestoCJF pNuevo = new PuestoCJF()
                    {
                        Puesto = e.nom_puesto,
                        FechaInicioVigencia = DateTime.Now,
                        FechaFinVigencia = DateTime.Now.AddYears(50)
                    };
                    context.PuestoCJF.Add(pNuevo);
                    context.SaveChanges();

                    r.Puesto = pNuevo.Puesto;
                    r.FkPuesto = pNuevo.Id;
                }
                else
                {
                    r.Puesto = puesto.Puesto;
                    r.FkPuesto = puesto.Id;
                }
            }

            context.ResguardoTelefoniaCJF.Update(r);

            context.SaveChanges();
            return "Ok";
        }

        public ResguardoTelefoniaEF GetResguardoTelefoniaCJF(int id)
        {
            var query = (from resguardo in context.ResguardoTelefoniaCJF
                         join ri in context.ResgInvTelefoniaCJF on resguardo.Id equals ri.FkResguardo
                         join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                         join marca in context.MarcaCJF on inventario.FkMarca equals marca.Id
                         join modelo in context.ModeloCJF on inventario.FkModelo equals modelo.Id
                         where inventario.Tipo == 1
                         select new ResguardoTelefoniaEF
                         {
                             Id = resguardo.Id,
                             Perfil = resguardo.Perfil,
                             Clave = resguardo.Clave,
                             NombreInmueble = resguardo.NombreInmueble,
                             DireccionInmueble = resguardo.DireccionInmueble,
                             Puesto = resguardo.Puesto,
                             NumeroExpediente = resguardo.NumeroExpediente,
                             NombreCompleto = resguardo.NombreCompleto,
                             Adscripcion = resguardo.Adscripcion,
                             MDM = resguardo.MDM,
                             Implementacion = resguardo.Implementacion,
                             FechaResguardo = resguardo.FechaResguardo,
                             FechaBaja = resguardo.FechaBaja,
                             FechaCarga = resguardo.FechaCarga,
                             CambioSIM = resguardo.CambioSIM,
                             GuidArchivo = resguardo.GuidValidacion,
                             IMEI = resguardo.IMEI,
                             SIM = resguardo.SIM,
                             NumeroLinea = resguardo.NumeroDeLinea
                             //Inventario = GetInventarioTelefonia(resguardo.Id)
                         })
             .Where(x => id == x.Id);

            return query.First();
        }

        public DataTable GetInventario(int id)
        {
            var query = (from resguardo in context.ResguardoTelefoniaCJF
                         join ri in context.ResgInvTelefoniaCJF on resguardo.Id equals ri.FkResguardo
                         join inventario in context.InventarioTelefoniaCJF on ri.FkInventario equals inventario.Id
                         join marca in context.MarcaCJF on inventario.FkMarca equals marca.Id
                         join modelo in context.ModeloCJF on inventario.FkModelo equals modelo.Id
                         //join motivoBaja in context.CTMotivoBaja on resguardo.pkCTMotivoBaja equals motivoBaja.pkMotivo
                         join docAlta in context.ResguardoTelefoniaArchivosCJF on resguardo.Id equals docAlta.FkResguardo into g
                         from r in g.DefaultIfEmpty()
                         join docBaja in context.ResguardoTelefoniaBajaArch on resguardo.Id equals docBaja.fkResgTelBaja into c
                         from rBaja in c.DefaultIfEmpty()
                         join motivoBaja in context.CTMotivoBaja on resguardo.pkCTMotivoBaja equals motivoBaja.pkMotivo into m
                         from e in m.DefaultIfEmpty()
                         where inventario.Tipo == 1 && resguardo.FkProyecto == id
                         //where resguardo.NumeroExpediente.Contains(x => numExpB.Contains(x))
                         select new ConsultaInventarioCelulares
                         {
                             Id = resguardo.Id,
                             Perfil = resguardo.Perfil,
                             Clave = resguardo.Clave,
                             NombreInmueble = resguardo.NombreInmueble,
                             DireccionInmueble = resguardo.DireccionInmueble,
                             Puesto = resguardo.Puesto,
                             NumeroExpediente = resguardo.NumeroExpediente,
                             NumeroLinea = resguardo.NumeroDeLinea,
                             NombreCompleto = resguardo.NombreCompleto,
                             Adscripcion = resguardo.Adscripcion,
                             Marca = resguardo.Marca,
                             Modelo = resguardo.Modelo,
                             IMEI = resguardo.IMEI,
                             SIM = resguardo.SIM,
                             MDM = resguardo.MDM == true ? "1" : "0",
                             Implementacion = resguardo.Implementacion == true ? "1" : "0",
                             CambioSIM = resguardo.CambioSIM == true ? "1" : "0",
                             GuidArchivo = resguardo.GuidValidacion,
                             FechaBaja = resguardo.FechaBaja == null ? string.Empty : resguardo.FechaBaja.ToString(),
                             FechaCarga = resguardo.FechaCarga == null ? string.Empty : resguardo.FechaCarga.ToString(),
                             MotivoBaja = e.fcNombre,
                             FechaResguardo = resguardo.FechaResguardo == null ? string.Empty : resguardo.FechaResguardo.ToString(),
                             Reporte = resguardo.fcReporte,
                             InicioPago = resguardo.fdInicioPago == null ? string.Empty : resguardo.fdInicioPago.ToString(),
                             ContactoAlterno = resguardo.fcContactoAlterno,
                             ProyectoA = resguardo.FkProyecto ?? 0
                         });
            //DataTable dataTable = new DataTable("consulta");

            return ConvertToDatatable(query.ToList());
        }

        private static DataTable ConvertToDatatable<T>(List<T> data)
        {
            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            table.TableName = "Inventario";
            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];
                if (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    table.Columns.Add(prop.Name, prop.PropertyType.GetGenericArguments()[0]);
                else
                    table.Columns.Add(prop.Name, prop.PropertyType);
            }

            object[] values = new object[props.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = props[i].GetValue(item);
                }
                table.Rows.Add(values);
            }
            return table;
        }

        #endregion
    }
}