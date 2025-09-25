using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public class PivotRepository : IPivotRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public PivotRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public List<Contrato> GetContrato()
        {
            return context.Contrato.Select(x => new Contrato
            {
                pkContrato = x.pkContrato,
                fcConcepto = x.fcConcepto ?? "",
                fcCobertura = x.fcCobertura ?? "",
                fcNumContrato = x.fcNumContrato ?? "",
                fcPrestadorServicio = x.fcPrestadorServicio ?? "",
                fcEstatus = x.fcEstatus ?? "",
                fcInstrumento = x.fcInstrumento ?? "",
                fcProcedimientoAdjudicacion = x.fcProcedimientoAdjudicacion ?? "",
                fdFechaInicio = x.fdFechaInicio,
                fdFechaTermino = x.fdFechaTermino,
                fnMinimo = x.fnMinimo,
                fnMaximo = x.fnMaximo
            }).ToList();
        }

        public List<EmpleadoDireccionGeneralEF> GetEmpleadoDireccion()
        {
            var query = from empleado in context.EmpleadoDireccionGeneral
                        join ts in context.TipoSangre on empleado.fkTipoSangreEmpleadoDireccionGen equals ts.pkTipoSangre
                        join da in context.DireccionArea on empleado.fkDireccionAreaEmpleadoDireccionGen equals da.pkDireccionArea
                        join pu in context.PuestoCJF on empleado.fkPuestoCJFEmpleadoDireccionGen equals pu.Id
                        select new EmpleadoDireccionGeneralEF
                        {
                            TipoSangre = ts.fcNombre,
                            DireccionAreaE = da.fcNombre,
                            Puesto = pu.Puesto,
                            Expediente = empleado.fiExpediente,
                            NombreCompleto = empleado.fcNombre + " " + empleado.fcPaterno + " " + empleado.fcMaterno,
                            RFC = empleado.fcRFC,
                            Extension = empleado.fcExtension,
                            TelefonoCelular = empleado.fcTelefonoCelular,
                            Foto = empleado.fcFoto,
                            Genero = empleado.flGenero == true ? "Hombre" : "Mujer",
                            Nombramiento = empleado.fcNombramiento,
                            Edad = edad(empleado.fcRFC.Substring(4, 2), empleado.fcRFC.Substring(6, 2), empleado.fcRFC.Substring(8, 2)),
                            FechaIngresoCJF = empleado.fdIngresoCJF.Year,
                            FechaIngresoDireccion = empleado.fdIngresoDireccionArea.Year
                        };
            return query.ToList();
        }

        public List<JefeEF> GetJefePorEmpleadoId(int id)
        {
            var query = (from jefe in context.EmpleadoDireccionGeneral
                         join j in context.EmpleadoDireccionGeneralJefe on jefe.pkEmpleadoDireccionGen equals j.fkEmpleadoDireccionGeneral
                         where j.fiEmpleado == id
                         select new JefeEF
                         {
                             Jefe = jefe.fcNombre + " " + jefe.fcPaterno + " " + jefe.fcMaterno
                         })
                         .Take(1)
                         .ToList();
            return query;
        }

        public int edad(string anio, string mes, string dia)
        {
            var n = int.Parse(anio) > 50 ? "19" + anio : "20" + anio;

            DateTime nacimiento = new DateTime(int.Parse(n), int.Parse(mes), int.Parse(dia));
            int edad = DateTime.Now.Year - nacimiento.Year;

            if (DateTime.Now.Month < nacimiento.Month || (DateTime.Now.Month == nacimiento.Month && DateTime.Now.Day < nacimiento.Day))
                edad--;

            return edad;
        }
    }
}