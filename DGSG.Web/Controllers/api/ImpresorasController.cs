using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models.Graficas;
using DGSG.Web.Models.GraficasSharp;
using DGSG.Web.Models.GraficaTableroRetiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ImpresorasController : ControllerBase
    {

        private readonly IImpresorasRepository impresorasRepository;
        private readonly ISharpRepository sharpRepository;



        public ImpresorasController(IImpresorasRepository impresorasRepository, ISharpRepository sharpRepository)
        {
            this.impresorasRepository = impresorasRepository;
            this.sharpRepository = sharpRepository;
        }


        [HttpGet("busquedaSharp/{serie}")]
        public ActionResult Busque(string serie)
        {
            try
            {
                var aa = sharpRepository.Busqueda(serie);
                return Ok(aa);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }



        // GET: api/Impresoras
        //[AllowAnonymous]
        [HttpGet("Busqueda/{serie}")]
        public ActionResult Busqueda(string serie)
        {
            try
            {
                var qq = impresorasRepository.busqueda(serie);
                return Ok(qq);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("TableroSharp")]
        public ActionResult TableroSharp()
        {
            try
            {
                var tab = sharpRepository.GetTablero();
                //Gafica pastel
                ChartPie chartTotal = new ChartPie();
                chartTotal.Type = "pie";
                datasets datasets = new datasets();
                chartTotal.Labels.Add("Pendiente");
                datasets.data.Add(((dynamic)tab).total - ((dynamic)tab).totalActualizados);
                chartTotal.Labels.Add("Avance");
                datasets.data.Add(((dynamic)tab).totalActualizados);
                chartTotal.Datasets.Add(datasets);


                //barras estados
                ChartBar chartBarEstados = new ChartBar();
                chartBarEstados.Type = "horizontalBar";
                datasetBar datasetActualizado = new datasetBar();
                datasetBar datasetPendiente = new datasetBar();
                datasetActualizado.Label = "Actualizado";
                datasetPendiente.Label = "Pendiente";
                foreach (var item in ((dynamic)tab).estados)
                {
                    chartBarEstados.Labels.Add(item.GetType().GetProperty("estado").GetValue(item));
                    var cantidad = item.GetType().GetProperty("cantidad").GetValue(item);
                    var pendientes = item.GetType().GetProperty("pendiente").GetValue(item);

                    datasetActualizado.Data.Add(cantidad - pendientes);
                    datasetPendiente.Data.Add(pendientes);
                }
                chartBarEstados.Datasets.Add(datasetActualizado);
                chartBarEstados.Datasets.Add(datasetPendiente);

                //Lineas
                ChartLine graficaLine = new ChartLine();
                graficaLine.Type = "line";
                datasetLine actualizadosDataSet = new datasetLine();
                actualizadosDataSet.label = "Actualizados";

                foreach (var item in ((dynamic)tab).actualizadoDias)
                {
                    actualizadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    graficaLine.labels.Add(fecha1.ToShortDateString());
                }
                graficaLine.datasets.Add(actualizadosDataSet);



                GraficaTableroSharp tabSharp = new GraficaTableroSharp();

                tabSharp.total = ((dynamic)tab).total;
                tabSharp.pendientesSubir = ((dynamic)tab).totalActualizados;
                tabSharp.modelos = ((dynamic)tab).modelos;
                tabSharp.estadosRep = ((dynamic)tab).estados;
                tabSharp.fabricante = ((dynamic)tab).fabricante;
                tabSharp.chartTotal = chartTotal;
                tabSharp.barEstados = chartBarEstados;
                tabSharp.lineDias = graficaLine;

                return Ok(tabSharp);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }


        [HttpGet("TableroRetiro")]
        public ActionResult TableroRetiro()
        {
            try
            {
                var tab = impresorasRepository.GetTableroRetiro();
                //pie modelos
                ChartPie chartTotales = new ChartPie();
                chartTotales.Type = "pie";
                datasets datasets = new datasets();

                chartTotales.Labels.Add("Pendiente");
                datasets.data.Add(((dynamic)tab).total - ((dynamic)tab).totalBajaOp);
                chartTotales.Labels.Add("Avance");
                datasets.data.Add(((dynamic)tab).totalBajaOp);

                //foreach (var item in ((dynamic)tab).modelos)
                //{
                //    chartTotales.Labels.Add(item.GetType().GetProperty("modelo").GetValue(item));
                //    datasets.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                //    //datasets.data.Add(((dynamic)item).cantidad);
                //}
                chartTotales.Datasets.Add(datasets);

                //bar estados de la republica
                ChartBar chartBarEstados = new ChartBar();
                chartBarEstados.Type = "horizontalBar";
                datasetBar datasetGenerado = new datasetBar();
                datasetBar datasetPendiente = new datasetBar();
                datasetGenerado.Label = "Baja";
                datasetPendiente.Label = "Pendiente";

                foreach (var item in ((dynamic)tab).estadosRep)
                {
                    chartBarEstados.Labels.Add(item.GetType().GetProperty("estado").GetValue(item));
                    var cantidad = item.GetType().GetProperty("cantidad").GetValue(item);
                    var pendientes = item.GetType().GetProperty("pendiente").GetValue(item);

                    datasetGenerado.Data.Add(cantidad - pendientes);
                    datasetPendiente.Data.Add(pendientes);
                }
                chartBarEstados.Datasets.Add(datasetGenerado);
                chartBarEstados.Datasets.Add(datasetPendiente);

                ChartLine graficaLine = new ChartLine();
                graficaLine.Type = "line";
                datasetLine liberadosDataSet = new datasetLine();
                liberadosDataSet.label = "Liberados";
                datasetLine firmadosDataSet = new datasetLine();
                firmadosDataSet.label = "Firmados";
                datasetLine documentosDataSet = new datasetLine();
                documentosDataSet.label = "Baja operativa";

                foreach (var item in ((dynamic)tab).liberadoDias)
                {
                    liberadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    graficaLine.labels.Add(fecha1.ToShortDateString());
                }
                foreach (var item in ((dynamic)tab).fimadoDias)
                {
                    //firmadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    if (!graficaLine.labels.Contains(fecha1.ToShortDateString()))
                    {
                        graficaLine.labels.Add(fecha1.ToShortDateString());
                        firmadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    else
                    {
                        firmadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    //graficaLine.labels.Add(fecha1.ToShortDateString());
                }
                foreach (var item in ((dynamic)tab).documentoDias)
                {
                    //documentosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    if (!graficaLine.labels.Contains(fecha1.ToShortDateString()))
                    {
                        graficaLine.labels.Add(fecha1.ToShortDateString());
                        documentosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    else
                    {
                        documentosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    //graficaLine.labels.Add(fecha1.ToShortDateString());
                }

                graficaLine.datasets.Add(liberadosDataSet);
                graficaLine.datasets.Add(firmadosDataSet);
                graficaLine.datasets.Add(documentosDataSet);

                TableroRetiro tabRetiro = new TableroRetiro();

                tabRetiro.Total = ((dynamic)tab).total;
                tabRetiro.PendientesLiberar = ((dynamic)tab).totalLiberados;
                tabRetiro.PendientesBajaOperativa = ((dynamic)tab).totalBajaOp;
                tabRetiro.PendientesDocumentancion = ((dynamic)tab).totalDocBajaOp;
                tabRetiro.Modelos = ((dynamic)tab).modelos;
                tabRetiro.EstadosRep = ((dynamic)tab).estadosRep;
                tabRetiro.chartTotal = chartTotales;
                tabRetiro.barEstados = chartBarEstados;
                tabRetiro.lineDias = graficaLine;

                return Ok(tabRetiro);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet("GetEstadosRep")]
        public ActionResult GetEstadosRep()
        {
            try
            {
                return Ok(impresorasRepository.ListaEstadosRep());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet("GetEstadosRepCierre")]
        public ActionResult GetEstadosRepCierre()
        {
            try
            {
                return Ok(impresorasRepository.ListaEstadosRepCierre());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet("GetCiudadesPorEstadoCierre")]
        public ActionResult GetCiudadesPorEstadoCierre()
        {
            try
            {
                return Ok(impresorasRepository.ListaEstadosRepCierre());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        
        [HttpGet("TableroRetiroCDMX")]
        public ActionResult TableroRetiroCDMX()
        {
            try
            {
                var tab = impresorasRepository.GetTableroRetiroCDMX();
                //pie modelos
                ChartPie chartModelos = new ChartPie();
                chartModelos.Type = "pie";
                datasets datasets = new datasets();
                foreach (var item in ((dynamic)tab).modelos)
                {
                    chartModelos.Labels.Add(item.GetType().GetProperty("modelo").GetValue(item));
                    datasets.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    //datasets.data.Add(((dynamic)item).cantidad);
                }
                chartModelos.Datasets.Add(datasets);

                //bar estados de la republica
                ChartBar chartBarEstados = new ChartBar();
                chartBarEstados.Type = "horizontalBar";
                datasetBar datasetGenerado = new datasetBar();
                datasetBar datasetPendiente = new datasetBar();
                datasetGenerado.Label = "Baja";
                datasetPendiente.Label = "Pendiente";

                foreach (var item in ((dynamic)tab).edificios)
                {
                    chartBarEstados.Labels.Add(item.GetType().GetProperty("edificio").GetValue(item));
                    var cantidad = item.GetType().GetProperty("cantidad").GetValue(item);
                    var pendientes = item.GetType().GetProperty("pendiente").GetValue(item);

                    datasetGenerado.Data.Add(cantidad - pendientes);
                    datasetPendiente.Data.Add(pendientes);
                }
                chartBarEstados.Datasets.Add(datasetGenerado);
                chartBarEstados.Datasets.Add(datasetPendiente);

                ChartLine graficaLine = new ChartLine();
                graficaLine.Type = "line";
                datasetLine liberadosDataSet = new datasetLine();
                liberadosDataSet.label = "Liberados";
                datasetLine firmadosDataSet = new datasetLine();
                firmadosDataSet.label = "Firmados";
                datasetLine documentosDataSet = new datasetLine();
                documentosDataSet.label = "Baja operativa";

                foreach (var item in ((dynamic)tab).liberadoDias)
                {
                    liberadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    graficaLine.labels.Add(fecha1.ToShortDateString());
                }
                foreach (var item in ((dynamic)tab).fimadoDias)
                {
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    if (!graficaLine.labels.Contains(fecha1.ToShortDateString()))
                    {
                        graficaLine.labels.Add(fecha1.ToShortDateString());
                        firmadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    else
                    {
                        //graficaLine.labels.Add(fecha1.ToShortDateString());
                        firmadosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }

                    //graficaLine.labels.Add(fecha1.ToShortDateString());
                }
                foreach (var item in ((dynamic)tab).documentoDias)
                {
                    var fecha = item.GetType().GetProperty("fecha").GetValue(item);
                    DateTime fecha1 = fecha.GetType().GetProperty("Date").GetValue(fecha);
                    if (!graficaLine.labels.Contains(fecha1.ToShortDateString()))
                    {
                        graficaLine.labels.Add(fecha1.ToShortDateString());
                        documentosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    else
                    {
                        //graficaLine.labels.Add(fecha1.ToShortDateString());
                        documentosDataSet.data.Add(item.GetType().GetProperty("cantidad").GetValue(item));
                    }
                    //graficaLine.labels.Add(fecha1.ToShortDateString());
                }

                graficaLine.datasets.Add(liberadosDataSet);
                graficaLine.datasets.Add(firmadosDataSet);
                graficaLine.datasets.Add(documentosDataSet);

                TableroRetiro tabRetiro = new TableroRetiro();

                tabRetiro.Total = ((dynamic)tab).total;
                tabRetiro.PendientesLiberar = ((dynamic)tab).totalLiberados;
                tabRetiro.PendientesBajaOperativa = ((dynamic)tab).totalBajaOp;
                tabRetiro.PendientesDocumentancion = ((dynamic)tab).totalDocBajaOp;
                tabRetiro.Modelos = ((dynamic)tab).modelos;
                tabRetiro.EstadosRep = ((dynamic)tab).edificios;
                //tabRetiro.chartModelos = chartModelos;
                tabRetiro.barEstados = chartBarEstados;
                tabRetiro.lineDias = graficaLine;
                

                return Ok(tabRetiro);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet("BusquedaRetiroEstado/{estado}")]
        public ActionResult BusquedaRetiroEstado(string estado)
        {
            try
            {
                return Ok(impresorasRepository.CiudadesPorEstado(estado));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet("CierresPorCiudad/{ciudad}")]
        public ActionResult CierresPorCiudad(string ciudad)
        {
            try
            {
                return Ok(impresorasRepository.CierrePorCiudad(ciudad));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException.Message);
            }
        }
    }
}
