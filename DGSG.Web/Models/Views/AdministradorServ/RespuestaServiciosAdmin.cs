using System.Collections.Generic;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaServiciosAdmin
    {
        public RespuestaServiciosAdmin(List<ComboServicioDG> anio, 
            List<ComboServicioDG> servicios, 
            List<ComboServicioDG> administraciones)
        {
            this.anio = anio;
            //this.mes = mes;
            this.servicios = servicios;
            this.administraciones = administraciones;
        }
        public List<ComboServicioDG> anio { get; set; }
        //public List<ComboServicioDG> mes { get; set; }
        public List<ComboServicioDG> servicios { get; set; }
        public List<ComboServicioDG> administraciones { get; set; }

    }
}
