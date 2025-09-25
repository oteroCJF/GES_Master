using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.ResguardoTelefonia;
using DGSG.Infraestructure.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public class ResguardoRepository : IResguardoRepository
    {
        private readonly HerramientasContext context;
        private readonly BD_HerramientasDGSGContext herramientasDGSGContext;

        public ResguardoRepository(HerramientasContext context,
                                   BD_HerramientasDGSGContext herramientasDGSGContext)
        {
            this.context = context;
            this.herramientasDGSGContext = herramientasDGSGContext;
        }

        public IEnumerable<BusquedaResguardo> GetAll()
        {
            return context.BusquedaResguardos.ToList();
        }

        //public IEnumerable<BusquedaResguardo> busqueda(string text)
        //{
        //    return context.BusquedaResguardos
        //                  .FromSql("exec uspResguardoTelefoniaBusqueda {0}", text)
        //                  .ToList();
        //}

        public IEnumerable<BusquedaResguardo> busqueda(string text)
        {
            return herramientasDGSGContext.ResguardoTelefoniaCJF
                                          .Where(x => x.NombreCompleto.StartsWith(text))
                                          .Select(x => new BusquedaResguardo
                                          {
                                              Id = x.Id,
                                              FkPerfil = x.FkPerfil,
                                              Perfil = x.Perfil,
                                              Clave = x.FkPerfil == 1 ? x.Clave : "",
                                              NombreInmueble = x.FkPerfil == 1 ? x.NombreInmueble : "",
                                              DireccionInmueble = x.FkPerfil == 1 ? x.DireccionInmueble : "",
                                              Puesto = x.FkPerfil == 1 ? x.Puesto : "",
                                              NumeroExpediente = x.FkPerfil == 1 ? x.NumeroExpediente : "",
                                              NombreCompleto = x.NombreCompleto,
                                              Adscripcion = x.FkPerfil == 1 ? x.Adscripcion : "",
                                              IMEI = x.FkPerfil == 1 ? x.IMEI : "",
                                              SIM = x.FkPerfil == 1 ? x.SIM : "",
                                              NumeroDeLinea = x.FkPerfil == 1 ? x.NumeroDeLinea : "",
                                              Tipo = x.FechaBaja.HasValue ? 1 : 0
                                          })
                                          .ToList();

            //return context.BusquedaResguardos
            //              .FromSql("exec uspResguardoTelefoniaBusqueda {0}", text)
            //              .ToList();
        }

        public Resguardo GetResguardoId(int Id)
        {
            Resguardo resg = new Resguardo();
            //resg = context.Resguardo.FromSql("exec uspResguardoTelefoniaSelectId {0}", Id).FirstOrDefault();

            var query = (from resguardo in herramientasDGSGContext.ResguardoTelefoniaCJF
                         join archivos in herramientasDGSGContext.ResguardoTelefoniaArchivosCJF on resguardo.Id equals archivos.FkResguardo into x
                         from g1 in x.DefaultIfEmpty() //left join
                         join archivosBaja in herramientasDGSGContext.ResguardoTelefoniaBajaArch on resguardo.Id equals archivosBaja.fkResgTelBaja into p
                         from aa in p.DefaultIfEmpty() //left join
                         join baja in herramientasDGSGContext.ResguardoTelefoniaBaja on resguardo.Id equals baja.fkResgTelefonia into b
                         from bajaR in b.DefaultIfEmpty()//left join
                         join motivo in herramientasDGSGContext.CTMotivoBaja on resguardo.pkCTMotivoBaja equals motivo.pkMotivo into mot
                         from m in mot.DefaultIfEmpty()
                         where resguardo.Id.Equals(Id)
                         select new Resguardo
                         {
                             Id = resguardo.Id,
                             FkPerfil = resguardo.FkPerfil,
                             Perfil = resguardo.Perfil,
                             Clave = resguardo.Clave,
                             NombreInmueble = resguardo.NombreInmueble,
                             DireccionInmueble = resguardo.DireccionInmueble,
                             Puesto = resguardo.Puesto,
                             NumeroExpediente = resguardo.NumeroExpediente,
                             NombreCompleto = resguardo.NombreCompleto,
                             Adscripcion = resguardo.Adscripcion,
                             IMEI = resguardo.IMEI,
                             SIM = resguardo.SIM,
                             NumeroDeLinea = resguardo.NumeroDeLinea,
                             FechaResguardo = resguardo.FechaResguardo,
                             Implementacion = resguardo.Implementacion,
                             FechaBaja = resguardo.FechaBaja,
                             Archivo = g1.Guid,
                             CambioSIM = resguardo.CambioSIM == null ? false : true,
                             GuidValidacion = resguardo.GuidValidacion,
                             MDM = resguardo.MDM ?? false,
                             GuidBaja = bajaR.fcGuidValidacion,
                             ArchivoBaja = aa.fcGuidValidacion,
                             idBaja = resguardo.pkCTMotivoBaja,
                             motivoBaja = m.fcNombre
                         })
                         .FirstOrDefault();

            query.Accesorios = context.Accesorio.FromSql("exec uspResguardoTelefoniaAccesoriosSelectId {0}", Id).ToList();
            return query;
        }

        public int ActualizarFecha(int id, bool mdm, string guid, bool cambiosim)
        {
            return context.Database
                    .ExecuteSqlCommand("exec uspResguardoTelefoniaActualizarFecha {0},{1},{2},{3}", id, mdm, guid, cambiosim);
        }

        public int InsertArchivo(int id, string fileName, string contentType, int lenght, string guid)
        {
            return context.Database
                    .ExecuteSqlCommand("exec uspResguardoTelefoniaArchivoInsert {0},{1},{2},{3},{4}", id, guid, fileName, lenght, contentType);
        }

        public int InsertArchivoBaja(int id, string filename, string guid)
        {
            ResguardoTelefoniaBajaArch resguardo = new ResguardoTelefoniaBajaArch()
            {
                fkResgTelBaja = id,
                fcGuidValidacion = guid,
                fcNombreOriginal = filename,
                fdCarga = DateTime.Now
            };

            herramientasDGSGContext.ResguardoTelefoniaBajaArch.Add(resguardo);
            return herramientasDGSGContext.SaveChanges();
        }

        public ArchivoTelefonia BuscarGuid(string guid)
        {
            ArchivoTelefonia archivoTelefonia = new ArchivoTelefonia();
            archivoTelefonia = context.Archivo.FromSql("exec uspResguardoTelefoniaArchivoGuid {0}", guid).FirstOrDefault();
            return archivoTelefonia;
        }

        public ArchivoTelefonia BuscarGuidBaja(string guid)
        {
            return herramientasDGSGContext.ResguardoTelefoniaBajaArch
                                          .Select(z => new ArchivoTelefonia
                                          {
                                              Guid = z.fcGuidValidacion,
                                              NombreOriginal = z.fcNombreOriginal,
                                              Id = z.fkResgTelBaja
                                          })
                                          .FirstOrDefault(x => x.Guid == guid);
        }

        public ResguardoValidacion resguardoValidacionGuid(string guid)
        {
            return context.ResguardoValidacion
                            .FromSql("exec uspResguardoValidacionGuid {0}", guid)
                            .FirstOrDefault();
        }

        public ResguardoValidacion resguardoBajaValidacionGuid(string guid)
        {
            return (from resgBaja in herramientasDGSGContext.ResguardoTelefoniaBaja
                    where resgBaja.fcGuidValidacion == guid
                    select new ResguardoValidacion
                    {
                        Id = resgBaja.fkResgTelefonia ?? 0,
                        GuidValidacion = resgBaja.fcGuidValidacion
                    })
                    .FirstOrDefault();
        }
    }
}