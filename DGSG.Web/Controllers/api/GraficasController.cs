using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Graficas;
using DGSG.Infraestructure.ModelEF.Sharp;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models.Graficas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace DGSG.Web.Controllers.api
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GraficasController : ControllerBase
    {
        private readonly IGraficasRepository repository;
        private readonly ITableroAdministradorRepository tableroAdministrador;
        private readonly ITableroAdministradorSharp tableroAdministradorSharp;

        public GraficasController(IGraficasRepository repository, 
                                  ITableroAdministradorRepository tableroAdministrador,
                                  ITableroAdministradorSharp tableroAdministradorSharp)
        {
            this.repository = repository;
            this.tableroAdministrador = tableroAdministrador;
            this.tableroAdministradorSharp = tableroAdministradorSharp;
        }
        // GET: api/Graficas
        [HttpGet]
        [Route("GraficaTotalDirector")]
        public ActionResult GraficaTotalDirector()
        {
            try
            {
                //bd
                IEnumerable<GraficaTotalDirector> totales = repository.TotalesDirector(Utilerias.UsuarioDominio(User.Identity.Name));
                ResultadoGraficaTotalDirector resultadoGrafica = new ResultadoGraficaTotalDirector();
                ChartPie chartPie = new ChartPie();
                ChartBar chartBar = new ChartBar();
                int total = 0;
                int totalPendiente = 0;           

                chartPie.Type = "Pie";
                chartBar.Type = "horizontalBar";
                datasets datasets = new datasets();
                datasetBar datasetBar1Pendientes = new datasetBar();
                datasetBar1Pendientes.Label = "Generados";
                datasetBar datasetBar1Total = new datasetBar();
                datasetBar1Total.Label = "Pendientes";

                foreach (GraficaTotalDirector item in totales)
                {
                    total += item.Total;
                    totalPendiente += item.Pendiente;
                    //inmueble
                    resultadoGrafica.inmuebles.Add(new Inmueble() { Clave = item.Clave, Nombre = item.Nombre, Pendiente = item.Pendiente, Total = item.Total });
                    //pie
                    datasets.data.Add(item.Total);
                    chartPie.Labels.Add(item.Nombre);
                    chartBar.Labels.Add(item.Nombre);

                    datasetBar1Pendientes.Data.Add(item.Total - item.Pendiente);
                    datasetBar1Total.Data.Add(item.Pendiente);                    
                }
                //pie
                chartBar.Datasets.Add(datasetBar1Pendientes);
                chartBar.Datasets.Add(datasetBar1Total);
                chartPie.Datasets.Add(datasets);
                resultadoGrafica.Total = total;
                resultadoGrafica.TotalPendiente = totalPendiente;
                resultadoGrafica.pieTotales = chartPie;
                resultadoGrafica.barTotales = chartBar;

                return Ok(resultadoGrafica);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GraficaTotalAdministrador")]
        public ActionResult GraficaTotalAdministrador(int proyecto)
        {
            try
            {
                var resultado = tableroAdministrador.TableroAdministradorResguardos(proyecto);

                //pie general
                ChartPie pieGeneral = new ChartPie();
                pieGeneral.Type = "Pie";
                pieGeneral.Labels.Add("Pendiente");
                pieGeneral.Labels.Add("Firmado");
                datasets datasets = new datasets();
                datasets.data.Add(((dynamic)resultado).cantCargados - ((dynamic)resultado).cantFirmados);
                datasets.data.Add(((dynamic)resultado).cantFirmados);
                pieGeneral.Datasets.Add(datasets);

                //pie cambio sim
                ChartPie pieSim = new ChartPie();
                pieSim.Type = "Pie";
                pieSim.Labels.Add("Sin solicitudes");
                pieSim.Labels.Add("Cambio SIM");
                datasets = new datasets();
                datasets.data.Add(((dynamic)resultado).cantFirmados - ((dynamic)resultado).cantCambioSIM);
                datasets.data.Add(((dynamic)resultado).cantCambioSIM);
                pieSim.Datasets.Add(datasets);

                //pie cambio mdm
                ChartPie pieMdm = new ChartPie();
                pieMdm.Type = "Pie";
                pieMdm.Labels.Add("Sin solicitudes");
                pieMdm.Labels.Add("MDM");
                datasets = new datasets();
                datasets.data.Add(((dynamic)resultado).cantFirmados - ((dynamic)resultado).cantMDM);
                datasets.data.Add(((dynamic)resultado).cantMDM);
                pieMdm.Datasets.Add(datasets);

                //line firmados
                ChartLine lineFirmados = new ChartLine();
                lineFirmados.Type = "line";
                datasetLine lineDataSet = new datasetLine();
                lineDataSet.label = "Firmados";
                
                foreach (var item in ((dynamic)resultado).firmadosDias)
                {
                    //var cantidad = item.GetType().GetProperty("cantidad").GetValue(item);
                    lineDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha= item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    lineFirmados.labels.Add(fecha1.ToShortDateString());
                }

                lineFirmados.datasets.Add(lineDataSet);

                //bar inmuebles
                ChartBar chartBarInmuebles = new ChartBar();
                chartBarInmuebles.Type = "horizontalBar";
                datasetBar datasetGenerado = new datasetBar();
                datasetBar datasetPendiente = new datasetBar();
                datasetGenerado.Label = "Generado";
                datasetPendiente.Label = "Pendiente";

                foreach (var item in ((dynamic)resultado).inmuebles)
                {
                    var clave = item.GetType().GetProperty("clave").GetValue(item);
                    var inmueble = item.GetType().GetProperty("inmueble").GetValue(item);
                    var totalFirmados = item.GetType().GetProperty("totalFirmados").GetValue(item);
                    var totalPendiente = item.GetType().GetProperty("totalPendiente").GetValue(item);

                    var total = totalFirmados + totalPendiente;

                    chartBarInmuebles.Labels.Add(inmueble);
                    datasetGenerado.Data.Add(total - totalPendiente);
                    datasetPendiente.Data.Add(totalPendiente);
                }

                chartBarInmuebles.Datasets.Add(datasetGenerado);
                chartBarInmuebles.Datasets.Add(datasetPendiente);

                //resultado
                ResultadoGraficaAdministrador resultadoGrafica = new ResultadoGraficaAdministrador();

                resultadoGrafica.cantCargados = ((dynamic)resultado).cantCargados;
                resultadoGrafica.cantFirmados = ((dynamic)resultado).cantFirmados;
                resultadoGrafica.cantCambioSIM = ((dynamic)resultado).cantCambioSIM;
                resultadoGrafica.MDM = ((dynamic)resultado).cantMDM;
                resultadoGrafica.pieGeneral = pieGeneral;
                resultadoGrafica.pieSim = pieSim;
                resultadoGrafica.pieMdm = pieMdm;
                resultadoGrafica.lineFirmados = lineFirmados;
                resultadoGrafica.puestos = ((dynamic)resultado).puesto;
                resultadoGrafica.marcaModelo = ((dynamic)resultado).marcaModelos;
                resultadoGrafica.barInmuebles = chartBarInmuebles;

                return Ok(resultadoGrafica);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpGet]
        [Route("GraficasTableroSharp")]
        public ActionResult GraficasTableroSharp()
        {
            try
            {
                RespuestaTableroAdminSharp r = tableroAdministradorSharp.TableroGraficasSharp();
                //pie marcas - modelo
                ChartPie pieMarcas = new ChartPie();
                pieMarcas.Type = "Pie";
                datasets datasets = new datasets();

                foreach (var item in r.ListaMarcas)
                {
                    pieMarcas.Labels.Add(item.Marca + " - " + item.Modelo);
                    datasets.data.Add(item.Total);
                }

                pieMarcas.Datasets.Add(datasets);

                //bar estados
                ChartBar chartBarEstados = new ChartBar();
                chartBarEstados.Type = "Bar";
                datasetBar datasetTotal = new datasetBar();
                datasetBar datasetDocumentacion = new datasetBar();
                datasetTotal.Label = "Pendiente";
                datasetDocumentacion.Label = "Con documentación";

                foreach (var item in r.ListaCircuito)
                {
                    chartBarEstados.Labels.Add(item.Estado);
                    datasetTotal.Data.Add(item.Total - item.ConDocumento);
                    datasetDocumentacion.Data.Add(item.ConDocumento);
                }

                chartBarEstados.Datasets.Add(datasetTotal);
                chartBarEstados.Datasets.Add(datasetDocumentacion);

                return Ok(new { r, pieMarcas, chartBarEstados });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // GET: api/Graficas/5
        [HttpGet("{id}", Name = "Get")]
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Graficas
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT: api/Graficas/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
