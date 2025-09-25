using DGSG.Web.Models.Graficas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGSG.Web.Models.Views.Director
{
    public class RespuestaFacturas
    {
        public RespuestaFacturas(List<ushort> primavera,
            List<string> mes,
            List<string> servicio,
            int totalRegistros,
            int facturasValidas,
            int facturasRechazadas,
            int facturasNoRepo,
            ChartPie ChartFacturas,
            List<string> estatus)
        {
            this.primavera = primavera;
            this.mes = mes;
            this.servicio = servicio;
            this.totalRegistros = totalRegistros;
            this.facturasValidas = facturasValidas;
            this.facturasRechazadas = facturasRechazadas;
            this.facturasNoRepo = facturasNoRepo;
            this.ChartFacturas = ChartFacturas;
            this.estatus = estatus;
        }

        public List<ushort> primavera { get; set; }
        public List<string> mes { get; set; }
        public List <string> servicio { get; set; }
        public int totalRegistros { get; set; }
        public int facturasValidas { get; set; }
        public int facturasRechazadas { get; set; }
        public int facturasNoRepo { get; set; }
        public ChartPie ChartFacturas { get; set; }
        public List<string> estatus { get; set; }
    }
}
