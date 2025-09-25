using DGSG.Web.Models.Graficas;
using Spire.Xls.Charts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.AdministradorServ
{
    public class RespuestaServiciosGeneral
    {
        public RespuestaServiciosGeneral(int totalRegistros,
            ChartPie chartPieFacturas,
            ChartPie chartPieNC,
            ChartPie chartSAT,
            ChartPie chartDG,
            ChartLine chartLineCreado,
            ChartBar chartBarServicios)
        {
            this.totalRegistros = totalRegistros;
            this.chartPieFacturas = chartPieFacturas;
            this.chartPieNC = chartPieNC;
            this.chartSAT = chartSAT;
            this.chartDG = chartDG;
            this.chartLineCreado = chartLineCreado;
            this.chartBarServicios = chartBarServicios;
        }
        public RespuestaServiciosGeneral(List<ComboServicioDG> anio, 
            List<ComboServicioDG> mes, 
            List<ComboServicioDG> servicios, 
            List<ComboServicioDG> administraciones, 
            int totalRegistros, 
            ChartPie chartPieFacturas, 
            ChartPie chartPieNC, 
            ChartPie chartSAT, 
            ChartPie chartDG, 
            ChartLine chartLineCreado, 
            ChartBar chartBarServicios)
        {
            this.anio = anio;
            this.mes = mes;
            this.servicios = servicios;
            this.administraciones = administraciones;
            this.totalRegistros = totalRegistros;
            this.chartPieFacturas = chartPieFacturas;
            this.chartPieNC = chartPieNC;
            this.chartSAT = chartSAT;
            this.chartDG = chartDG;
            this.chartLineCreado = chartLineCreado;
            this.chartBarServicios = chartBarServicios;
        }
        public List<ComboServicioDG> anio { get; set; }
        public List<ComboServicioDG> mes { get; set; }
        public List<ComboServicioDG> servicios { get; set; }
        public List<ComboServicioDG> administraciones { get; set; }

        public int totalRegistros { get; set; }
        //graficas
        public ChartPie chartPieFacturas { get; set; }
        public ChartPie chartPieNC { get; set; }
        public ChartPie chartSAT { get; set; }
        public ChartPie chartDG { get; set; }
        public ChartLine chartLineCreado { get; set; }
        public ChartBar chartBarServicios { get; set; }
    }
}
