using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace DGSG.Infraestructure.Repositories
{
    public class PlantillaRepository : IPlantillaRepository
    {
        private readonly PlantillaContext context;        

        public PlantillaRepository(PlantillaContext context)
        {
            this.context = context;          
        }

        /// <summary>
        /// info de empleado
        /// </summary>
        /// <param name="numExpediente">número de expediente</param>
        /// <returns>clase con información de empleado</returns>
        public EmpleadoPlantilla EmpleadoPorNumExpediente(string numExpediente)
        {
            return context.Plantilla
                        .FromSql("SELECT exp, nombre, paterno, materno, rfc, nom_puesto, " +
                            "adscripcion, num_plaza, fech_ini_nomb, fech_fin_nomb, tpo_nomb, SatusEmp, fech_baja, " +
                            "[Inicio Lic/Susp] as Inicio_lic_sup, [Fin Lic/Susp] as Fin_lic_susp, Observ " +
                            "FROM Vw_Empleados_DGSG WHERE exp = {0}", numExpediente)
                        .Select(x => new EmpleadoPlantilla
                        {
                            exp = x.exp,
                            nombre = x.nombre.Trim(),
                            paterno = x.paterno.Trim(),
                            materno = x.materno.Trim(),
                            rfc = x.rfc.Trim(),
                            nom_puesto = x.nom_puesto.Trim(),
                            adscripcion = x.adscripcion.Trim(),
                            num_plaza = x.num_plaza,
                            fech_ini_nomb = x.fech_ini_nomb,
                            fech_fin_nomb = x.fech_fin_nomb.Trim(),
                            tpo_nomb = x.tpo_nomb.Trim(),
                            SatusEmp = x.SatusEmp.Trim(),
                            fech_baja = x.fech_baja.Trim(),
                            Inicio_lic_sup = x.Inicio_lic_sup.Trim(),
                            Fin_lic_susp = x.Fin_lic_susp.Trim(),
                            Observ = x.Observ.Trim()
                        })
                        .AsNoTracking()
                        .FirstOrDefault();
        }


        /// <summary>
        /// checar si existe empleado en la plantilla
        /// </summary>
        /// <param name="numExpediente">número de expediente</param>
        /// <returns>true si existe empleado</returns>
        public bool ExisteEmpleado(string numExpediente)
        {
            return context.Plantilla
                        .FromSql("SELECT exp, nombre, paterno, materno, rfc, nom_puesto, " +
                            "adscripcion, num_plaza, fech_ini_nomb, fech_fin_nomb, tpo_nomb, SatusEmp, fech_baja, " +
                            "[Inicio Lic/Susp] as Inicio_lic_sup, [Fin Lic/Susp] as Fin_lic_susp, Observ " +
                            "FROM Vw_Empleados_DGSG WHERE exp = {0}", numExpediente)
                        .Select(x => new EmpleadoPlantilla
                        {
                            exp = x.exp
                        })
                        .Count() > 0;
        }
    }
}