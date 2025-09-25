using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Security.Cryptography;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public class DirectorRepository : IDirectorRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public DirectorRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public IQueryable<ResgTelInventarioDirector> GetInventarioDirector(string nombreDA)
        {
            var query = (from resguardo in context.ResguardoTelefoniaCJF
                         join inmueble in context.InmueblesCJF on resguardo.Clave equals inmueble.Clave
                         join inmEmp in context.InmuebleEmpleadoResponsableCJF on inmueble.Id equals inmEmp.FkInmueble
                         join empleadoD in context.EmpleadoDirector on inmEmp.FkEmpleado equals empleadoD.FkEmpleado
                         where empleadoD.Dominio.Equals(nombreDA)
                         select new ResgTelInventarioDirector
                         {
                             Id = resguardo.Id,
                             Puesto = resguardo.Puesto,
                             FechaResguardo = resguardo.FechaResguardo,
                             NombreCompleto = resguardo.NombreCompleto,
                             NumeroExpediente = resguardo.NumeroExpediente,
                             Guid = resguardo.GuidValidacion
                         });


            return query;
        }

        public bool DirectorResguardoPertenece(string nombreDA, int id)
        {
            var query = (from resguardo in context.ResguardoTelefoniaCJF
                         join inmueble in context.InmueblesCJF on resguardo.Clave equals inmueble.Clave
                         join inmEmp in context.InmuebleEmpleadoResponsableCJF on inmueble.Id equals inmEmp.FkInmueble
                         join empleadoD in context.EmpleadoDirector on inmEmp.FkEmpleado equals empleadoD.FkEmpleado
                         where resguardo.Id.Equals(id) && empleadoD.Dominio.Equals(nombreDA)
                         select new { resguardo.Id });

            return query.Count() > 0 ? true : false;
        }

        public List<DirectorInmueble> DirectorInmublesRelacionados(string dominio)
        {
            var query = (from empleado in context.EmpleadoDirector
                         join ie in context.InmuebleEmpleadoResponsableCJF on empleado.FkEmpleado equals ie.FkEmpleado
                         where empleado.Dominio.Equals(dominio)
                         select new DirectorInmueble { IdInmueble = ie.FkInmueble });

            return query.ToList();
        }

        public int Pertenece(string idInmuelble)
        {
            int i;
            for (i = 0; i <= idInmuelble.Length; i++)
            {
                if (idInmuelble[i] == '-')
                {
                    break;
                }
            }

            idInmuelble = idInmuelble.Substring(i+1);
            return Int32.Parse(idInmuelble);
        }

        
    }
}
