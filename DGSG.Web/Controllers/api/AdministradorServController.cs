using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models;
using DGSG.Web.Models.Graficas;
using DGSG.Web.Models.Views.AdministradorServ;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using NUglify.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Xml;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "policyAdministradorServ", AuthenticationSchemes = "Windows")]
    public class AdministradorServController : ControllerBase
    {
        private readonly IComedorRepository comedorRepository;
        private readonly IAdministradorServRepository repository;

        public AdministradorServController(IComedorRepository comedorRepository, IAdministradorServRepository repository)
        {
            this.comedorRepository = comedorRepository;
            this.repository = repository;
        }
        // GET: api/<AdministradorServController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<AdministradorServController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost]
        [Route("ActualizarDatosLuz")]
        public IActionResult ActualizarLuz([FromBody] PagoLuz pagoLuz)
        {
            try
            {
                int result = repository.ActualizarLuz(pagoLuz);
                if (result == 1)
                {
                    return Ok("Registro actualizado exitosamente");
                }
                else
                    return Ok("El registro no se pudo actualizar");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ActualizarDatosPotable")]
        public IActionResult ActualizarPotable([FromBody] PagoAguaPotable pagoPotable)
        {
            try
            {
                int result = repository.ActualizarPotable(pagoPotable);
                if (result == 1)
                {
                    return Ok("Registro actualizado exitosamente");
                }
                else
                    return Ok("El registro no se pudo actualizar");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet()]
        [Route("InsertarTratada")]
        public IActionResult ActualizarTratada(string mes, string inmueble, string monto)
        {
            try
            {
                double number = 0;
                bool canConvert = double.TryParse(monto, out number);
                if (canConvert == true)
                {
                    int a = repository.InsertTratada(mes, inmueble, monto);
                    if (a == 1)
                    {
                        return Ok("Campo dado de alta correctamente");
                    }
                    if (a == 2)
                    {
                        return Ok("El campo que intenta ingresar ya tiene un registro");
                    }
                    if (a == 3)
                    {
                        return Ok("Parece que no seleccionó fecha de la lista, si el problema persiste pregunte al administrador de la página");
                    }
                    if (a == 4)
                    {
                        return Ok("Parece que no seleccionó inmueble");
                    }
                }
                else
                    return Ok("Aparentemente el campo Monto, no esta escrito correctamente");
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet()]
        [Route("InsertarPotable")]
        public IActionResult ActualizarPotable(string periodo, string inmueble, string monto, string observacion)
        {
            try
            {
                double number = 0;
                bool canConvert = double.TryParse(monto, out number);
                if (canConvert == true)
                {
                    int a = repository.InsertPotable(periodo, inmueble, monto, observacion);
                    if (a == 1)
                    {
                        return Ok("Campo dado de alta correctamente");
                    }
                    if (a == 2)
                    {
                        return Ok("El campo que intenta ingresar ya tiene un registro");
                    }
                    if (a == 3)
                    {
                        return Ok("Parece que no seleccionó fecha de la lista, si el problema persiste pregunte al administrador de la página");
                    }
                    if (a == 4)
                    {
                        return Ok("Parece que no seleccionó inmueble");
                    }
                }
                else
                    return Ok("Aparentemente el campo Monto, no esta escrito correctamente");
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetDatosLuz")]
        public ActionResult GetDatosLuz()
        {
            try
            {
                var tab = repository.GetInfoLuz();

                ChartBar barrasLuz = new ChartBar();
                barrasLuz.Type = "bar";
                datasetBar datasetLuz = new datasetBar();

                foreach (var item in ((dynamic)tab).pagadoMes)
                {
                    barrasLuz.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasetLuz.Data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                barrasLuz.Datasets.Add(datasetLuz);


                TableroLuz tablero = new TableroLuz();
                tablero.direccion = ((dynamic)tab).direccion;
                tablero.mes = ((dynamic)tab).mes;
                tablero.poblado = ((dynamic)tab).poblado;
                tablero.barrasLuz = barrasLuz;
                tablero.totalPagado = ((dynamic)tab).totalPagado.ToString("C", CultureInfo.CurrentCulture);

                return Ok(tablero);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetResultadosLuz")]
        public object GetResultadosLuz(string mes, string poblado, string direccion)
        {
            var tab = repository.GetInfoLuzBasica();

            if (mes != "null")
            {
                tab = tab.Where(x => x.fcMes == mes).ToList();
            }
            if (poblado != "null")
            {
                tab = tab.Where(x => x.fcPoblado == poblado).ToList();
            }
            if (direccion != "null")
            {
                tab = tab.Where(x => x.fcDireccion == direccion).ToList();
            }

            return tab;
        }


        [HttpGet]
        [Route("GetDatosAguaPotable")]
        public ActionResult GetDatosAguaPotable()
        {
            try
            {
                var tab = repository.GetInformacionPotable();

                ChartPie p15 = new ChartPie();
                p15.Type = "pie";
                datasets datasets15 = new datasets();
                foreach (var item in ((dynamic)tab).pagos15)
                {
                    p15.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets15.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p15.Datasets.Add(datasets15);

                ChartPie p16 = new ChartPie();
                p16.Type = "pie";
                datasets datasets16 = new datasets();
                foreach (var item in ((dynamic)tab).pagos16)
                {
                    p16.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets16.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p16.Datasets.Add(datasets16);

                ChartPie p17 = new ChartPie();
                p17.Type = "pie";
                datasets datasets17 = new datasets();
                foreach (var item in ((dynamic)tab).pagos17)
                {
                    p17.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets17.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p17.Datasets.Add(datasets17);

                ChartPie p18 = new ChartPie();
                p18.Type = "pie";
                datasets datasets18 = new datasets();
                foreach (var item in ((dynamic)tab).pagos18)
                {
                    p18.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets18.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p18.Datasets.Add(datasets18);

                ChartPie p19 = new ChartPie();
                p19.Type = "pie";
                datasets datasets19 = new datasets();
                foreach (var item in ((dynamic)tab).pagos19)
                {
                    p19.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets19.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p19.Datasets.Add(datasets19);

                ChartPie p20 = new ChartPie();
                p20.Type = "pie";
                datasets datasets20 = new datasets();
                foreach (var item in ((dynamic)tab).pagos20)
                {
                    p20.Labels.Add(item.GetType().GetProperty("periodo").GetValue(item));
                    datasets20.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p20.Datasets.Add(datasets15);

                //Grafica de tiempo

                ChartLine lineaTiempo = new ChartLine();
                lineaTiempo.Type = "line";
                datasetLine datasetReforma80 = new datasetLine();
                datasetReforma80.label = "Reforma 80";
                datasetLine datasetBuca24 = new datasetLine();
                datasetBuca24.label = "Bucareli 24";
                datasetLine datasetInsur1888 = new datasetLine();
                datasetInsur1888.label = "Av. Insurgentes Sur 1888";
                datasetLine datasetRevo1886 = new datasetLine();
                datasetRevo1886.label = "Revolución 1886";
                datasetLine datasetCanoa = new datasetLine();
                datasetCanoa.label = "Canoa 79";
                datasetLine datasetCamelia = new datasetLine();
                datasetCamelia.label = "Camelia 35";
                datasetLine datasetAjusco = new datasetLine();
                datasetAjusco.label = "Picacho Ajusco 170";
                datasetLine datasetRevo1340 = new datasetLine();
                datasetRevo1340.label = "Av. Revolución 1340";
                datasetLine datasetGM = new datasetLine();
                datasetGM.label = "Gabriel Mancera No. 742";
                datasetLine datasetParques = new datasetLine();
                datasetParques.label = "Circuito de los Parques No. 256-B";
                datasetLine datasetEstrella = new datasetLine();
                datasetEstrella.label = "Cerro Estrella No. 33";
                datasetLine datasetIRP = new datasetLine();
                datasetIRP.label = "Ignacio Ramos Praslow 105";
                datasetLine datasetGuerrero = new datasetLine();
                datasetGuerrero.label = "Guerrero 144";
                datasetLine datasetRevo1884 = new datasetLine();
                datasetRevo1884.label = "Revolucion 1884";
                datasetLine datasetPico = new datasetLine();
                datasetPico.label = "Pico de Tolima";

                foreach (var item in ((dynamic)tab).porPrimaveraAjusco170)
                {
                    datasetAjusco.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                    lineaTiempo.labels.Add(item.GetType().GetProperty("anio").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraBucareli24)
                {
                    datasetBuca24.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraCamelia)
                {
                    datasetCamelia.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraCanoa79)
                {
                    datasetCanoa.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraEstrella)
                {
                    datasetEstrella.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraGM)
                {
                    datasetGM.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraGuerrero144)
                {
                    datasetGuerrero.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraInsur1888)
                {
                    datasetInsur1888.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraIRP)
                {
                    datasetIRP.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraParques)
                {
                    datasetParques.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraPico)
                {
                    datasetPico.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraReforma80)
                {
                    datasetReforma80.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraRevo1340)
                {
                    datasetRevo1340.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraRevo1884)
                {
                    datasetRevo1884.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).porPrimaveraRevo1886)
                {
                    datasetRevo1886.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                lineaTiempo.datasets.Add(datasetAjusco);
                lineaTiempo.datasets.Add(datasetBuca24);
                lineaTiempo.datasets.Add(datasetCamelia);
                lineaTiempo.datasets.Add(datasetCanoa);
                lineaTiempo.datasets.Add(datasetEstrella);
                lineaTiempo.datasets.Add(datasetGM);
                lineaTiempo.datasets.Add(datasetGuerrero);
                lineaTiempo.datasets.Add(datasetInsur1888);
                lineaTiempo.datasets.Add(datasetIRP);
                lineaTiempo.datasets.Add(datasetParques);
                lineaTiempo.datasets.Add(datasetPico);
                lineaTiempo.datasets.Add(datasetReforma80);
                lineaTiempo.datasets.Add(datasetRevo1340);
                lineaTiempo.datasets.Add(datasetRevo1884);
                lineaTiempo.datasets.Add(datasetRevo1886);

                TableroAgua tablero = new TableroAgua();

                tablero.primavera = ((dynamic)tab).primavera;
                tablero.periodo = ((dynamic)tab).periodo;
                tablero.inmuebles = ((dynamic)tab).inmuebles;
                tablero.chartMes15 = p15;
                tablero.chartMes16 = p16;
                tablero.chartMes17 = p17;
                tablero.chartMes18 = p18;
                tablero.chartMes19 = p19;
                tablero.chartMes20 = p20;
                tablero.TotalPagado = ((dynamic)tab).totalPagado.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado15 = ((dynamic)tab).pagado15.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado16 = ((dynamic)tab).pagado16.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado17 = ((dynamic)tab).pagado17.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado18 = ((dynamic)tab).pagado18.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado19 = ((dynamic)tab).pagado19.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado20 = ((dynamic)tab).pagado20.ToString("C", CultureInfo.CurrentCulture);
                tablero.linea = lineaTiempo;

                return Ok(tablero);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet()]
        [Route("BuscarResultadosTratada")]
        public object BuscarResultadosTratada(string primavera)
        {
            var tab = repository.GetInfoTratadaBasica();


            if (primavera != "null")
                tab = tab.Where(x => x.fdFecha.Year.ToString() == primavera).ToList();

            PagoAguasTratadasEF[] pag = new PagoAguasTratadasEF[tab.Count];

            for (int i = 0; i < tab.Count; i++)
            {
                pag[i] = new PagoAguasTratadasEF();
                pag[i].Inmueble = tab[i].fcInmueble;
                pag[i].Anio = tab[i].fdFecha.Year.ToString();
                pag[i].Mes = repository.intaMes(tab[i].fdFecha.Month);
                pag[i].Monto = StraModena(tab[i].fcMonto);
            }
            return pag.ToList();

        }

        public string StraModena(string str)
        {
            var a = Convert.ToDouble(str);
            return a.ToString("C", CultureInfo.CurrentCulture);
        }

        [HttpGet()]
        [Route("BuscarResultadosPotable")]
        public object BuscarResultadosPotable(string primavera, string periodo, string inmueble)
        {
            var tab = repository.GetInfoPotableBasica();
            if (primavera != "null")
                tab = tab.Where(x => x.fiAnio.ToString() == primavera).ToList();
            if (periodo != "null")
                tab = tab.Where(x => x.fcPeriodo == periodo).ToList();
            if (inmueble != "null")
                tab = tab.Where(x => x.fcInmueble == inmueble).ToList();
            var resultSinBasura = tab;

            PagoAguaPotableEF[] pagoAguas = new PagoAguaPotableEF[resultSinBasura.Count];

            for (int i = 0; i < resultSinBasura.Count; i++)
            {
                pagoAguas[i] = new PagoAguaPotableEF();
                pagoAguas[i].fcInmueble = resultSinBasura[i].fcInmueble;
                pagoAguas[i].fcObservaciones = resultSinBasura[i].fcObservaciones;
                pagoAguas[i].fcPeriodo = resultSinBasura[i].fcPeriodo;
                pagoAguas[i].fiAnio = resultSinBasura[i].fiAnio;
                if (resultSinBasura[i].fiMonto == null)
                {
                    pagoAguas[i].montoString = "Sin Pagos Registrados";
                }
                else
                {
                    pagoAguas[i].montoString = ((double)(resultSinBasura[i].fiMonto)).ToString("C", CultureInfo.CurrentCulture);
                }
            }



            RespuestaPotableDetalle qwerty = new RespuestaPotableDetalle();
            qwerty.tabla = pagoAguas.ToList();
            qwerty.total = resultSinBasura.Count();

            return qwerty;


        }


        [HttpGet]
        [Route("GetDatosAgua")]
        public ActionResult GetDatosAgua()
        {
            try
            {
                var tab = repository.GetInformacionTratada();

                ChartPie p15 = new ChartPie();
                p15.Type = "pie";
                datasets datasets15 = new datasets();
                foreach (var item in ((dynamic)tab).pagos15)
                {
                    p15.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets15.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p15.Datasets.Add(datasets15);

                ChartPie p16 = new ChartPie();
                p16.Type = "pie";
                datasets datasets16 = new datasets();
                foreach (var item in ((dynamic)tab).pagos16)
                {
                    p16.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets16.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p16.Datasets.Add(datasets16);

                ChartPie p17 = new ChartPie();
                p17.Type = "pie";
                datasets datasets17 = new datasets();
                foreach (var item in ((dynamic)tab).pagos17)
                {
                    p17.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets17.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p17.Datasets.Add(datasets17);

                ChartPie p18 = new ChartPie();
                p15.Type = "pie";
                datasets datasets18 = new datasets();
                foreach (var item in ((dynamic)tab).pagos18)
                {
                    p18.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets18.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p18.Datasets.Add(datasets18);

                ChartPie p19 = new ChartPie();
                p15.Type = "pie";
                datasets datasets19 = new datasets();
                foreach (var item in ((dynamic)tab).pagos19)
                {
                    p19.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets19.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p19.Datasets.Add(datasets19);

                ChartPie p20 = new ChartPie();
                p20.Type = "pie";
                datasets datasets20 = new datasets();
                foreach (var item in ((dynamic)tab).pagos20)
                {
                    p20.Labels.Add(item.GetType().GetProperty("mes").GetValue(item));
                    datasets20.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }
                p20.Datasets.Add(datasets20);

                //Barras Inmueble
                ChartBar chartBarInmuebles = new ChartBar();
                chartBarInmuebles.Type = "horizontalBar";
                //datasetBar datasetBarInmueble = new datasetBar();
                //datasetBar datasetBarInmueble2 = new datasetBar();
                //datasetBarInmueble.Label = "Inmueble1";
                //datasetBarInmueble2.Label = "Inmueble2";


                //Grafica de tiempo
                ChartLine lineaTiempo = new ChartLine();
                lineaTiempo.Type = "line";
                datasetLine datasetSanLazaro = new datasetLine();
                datasetSanLazaro.label = "San Lázaro";
                datasetLine datasetIJF = new datasetLine();
                datasetIJF.label = "Instituto de la Judicatura Federal";

                foreach (var item in ((dynamic)tab).primaveraSl)
                {
                    datasetSanLazaro.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                    lineaTiempo.labels.Add(item.GetType().GetProperty("anio").GetValue(item));
                }

                foreach (var item in ((dynamic)tab).primaveraIJF)
                {
                    datasetIJF.data.Add(item.GetType().GetProperty("monto").GetValue(item));
                }

                lineaTiempo.datasets.Add(datasetSanLazaro);
                lineaTiempo.datasets.Add(datasetIJF);

                List<string> mes = new List<string>();
                foreach (var item in ((dynamic)tab).mes)
                {
                    mes.Add(repository.intaMes(item));
                }

                TableroAgua tablero = new TableroAgua();

                tablero.chartMes15 = p15;
                tablero.chartMes16 = p16;
                tablero.chartMes17 = p17;
                tablero.chartMes18 = p18;
                tablero.chartMes19 = p19;
                tablero.chartMes20 = p20;
                tablero.primavera = ((dynamic)tab).primavera;
                tablero.inmuebles = ((dynamic)tab).inmuebles;
                tablero.periodo = mes;
                tablero.TotalPagado = ((dynamic)tab).totalpagado.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado15 = ((dynamic)tab).pagado15.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado16 = ((dynamic)tab).pagado16.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado17 = ((dynamic)tab).pagado17.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado18 = ((dynamic)tab).pagado18.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado19 = ((dynamic)tab).pagado19.ToString("C", CultureInfo.CurrentCulture);
                tablero.pagado20 = ((dynamic)tab).pagado20.ToString("C", CultureInfo.CurrentCulture);
                tablero.linea = lineaTiempo;


                return Ok(tablero);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetServicios")]
        public ObjectResult GetServicios()
        {
            try
            {
                SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();

                SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
                getListItemsRequestBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
                getListItemsRequestBody.rowLimit = "1000";

                SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
                getListItemsRequest.Body = getListItemsRequestBody;

                SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;

                DGSG.Web.Models.data sharePointdataResult = Utilerias.FromXml<DGSG.Web.Models.data>(result.Body.GetListItemsResult.InnerXml);

                //combos
                //var anio = sharePointdataResult.row
                //                              .GroupBy(w => w.ows_campo1)
                //                              .OrderByDescending(w => w.Count())
                //                              .Select(w => new ComboServicioDG {id=w.GetHashCode(),name=w.Key.ToString() })
                //                              .ToList();

                //var mes = sharePointdataResult.row
                //                              .GroupBy(w => w.ows_campo3)
                //                              .OrderByDescending(w => w.Count())
                //                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.ToString() })
                //                              .ToList();

                //var servicios = sharePointdataResult.row
                //                              .GroupBy(w => w.ows_campo4)
                //                              .OrderByDescending(w => w.Count())
                //                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.ToString() })
                //                              .ToList();

                //var administraciones = sharePointdataResult.row                
                //                              .GroupBy(w => w.ows_Administracion)
                //                              .OrderByDescending(w => w.Count())
                //                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.Substring(3) })
                //                              .ToList();

                //graficas
                //pie facturas
                var opFacturas = sharePointdataResult.row
                    .GroupBy(w => w.ows_Factura)
                    .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

                ChartPie chartPieFacturas = new ChartPie();
                chartPieFacturas.Type = "Pie";
                datasets datasets = new datasets();
                foreach (var o in opFacturas)
                {
                    datasets.data.Add(o.Total);
                    chartPieFacturas.Labels.Add(o.Opcion);
                }
                chartPieFacturas.Datasets.Add(datasets);

                //pie nota de credito
                var opNotasCredito = sharePointdataResult.row
                    .GroupBy(w => w.ows_NotaCredito)
                    .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

                ChartPie chartPieNC = new ChartPie();
                chartPieNC.Type = "Pie";
                datasets datasetsNC = new datasets();
                foreach (var o in opNotasCredito)
                {
                    datasetsNC.data.Add(o.Total);
                    chartPieNC.Labels.Add(o.Opcion);
                }
                chartPieNC.Datasets.Add(datasetsNC);

                //pie validación sat
                var opSAT = sharePointdataResult.row
                    .GroupBy(w => w.ows_ValidacionSat)
                    .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

                ChartPie chartPieSAT = new ChartPie();
                chartPieSAT.Type = "Pie";
                datasets datasetSAT = new datasets();
                foreach (var o in opSAT)
                {
                    datasetSAT.data.Add(o.Total);
                    chartPieSAT.Labels.Add(o.Opcion);
                }
                chartPieSAT.Datasets.Add(datasetSAT);

                //pie validación DGSG
                var opDGSG = sharePointdataResult.row
                    .GroupBy(w => w.ows_EstatusDG)
                    .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

                ChartPie chartPieDG = new ChartPie();
                chartPieDG.Type = "Pie";
                datasets datasetDG = new datasets();
                foreach (var o in opDGSG)
                {
                    datasetDG.data.Add(o.Total);
                    chartPieDG.Labels.Add(o.Opcion);
                }
                chartPieDG.Datasets.Add(datasetDG);

                //linea tiempo - creados
                var listFechaCreados = sharePointdataResult.row
                                .GroupBy(w => Convert.ToDateTime(w.ows_Created.Substring(0, 10)))
                                .OrderBy(w => w.Key)
                                .Select(w => new PieTotalesFacturas { Opcion = w.Key.ToString("dd/MM/yyyy"), Total = w.Count() });
                ChartLine lineCreados = new ChartLine();
                lineCreados.Type = "line";
                datasetLine lineDataSet = new datasetLine();
                lineDataSet.label = "Creado";

                foreach (var item in listFechaCreados)
                {
                    lineDataSet.data.Add(item.Total);
                    lineCreados.labels.Add(item.Opcion);
                }
                lineCreados.datasets.Add(lineDataSet);

                //chart bar servicios
                var barServicios = sharePointdataResult.row
                                              .GroupBy(w => w.ows_campo4)
                                              .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() })
                                              .ToList();

                ChartBar chartBarServicios = new ChartBar();
                chartBarServicios.Type = "Bar";
                datasetBar datasetServicios = new datasetBar();
                datasetServicios.Label = "Servicios";
                foreach (var item in barServicios)
                {
                    datasetServicios.Data.Add(item.Total);

                    chartBarServicios.Labels.Add(item.Opcion);
                }

                chartBarServicios.Datasets.Add(datasetServicios);

                RespuestaServiciosGeneral respuesta = new RespuestaServiciosGeneral(sharePointdataResult.ItemCount,
                                                                    chartPieFacturas,
                                                                    chartPieNC,
                                                                    chartPieSAT,
                                                                    chartPieDG,
                                                                    lineCreados,
                                                                    chartBarServicios);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetServiciosAdmin")]
        public ObjectResult GetServiciosAdmin()
        {
            try
            {
                SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();

                SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
                getListItemsRequestBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
                getListItemsRequestBody.rowLimit = "1000";

                SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
                getListItemsRequest.Body = getListItemsRequestBody;

                SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;

                data sharePointdataResult = Utilerias.FromXml<data>(result.Body.GetListItemsResult.InnerXml);

                //combos
                var anio = sharePointdataResult.row
                                              .GroupBy(w => w.ows_campo1)
                                              .OrderByDescending(w => w.Count())
                                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.ToString() })
                                              .ToList();

                //var mes = sharePointdataResult.row
                //                              .GroupBy(w => w.ows_campo3)
                //                              .OrderByDescending(w => w.Count())
                //                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.ToString() })
                //                              .ToList();

                var servicios = sharePointdataResult.row
                                              .GroupBy(w => w.ows_campo4)
                                              .OrderByDescending(w => w.Count())
                                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.ToString() })
                                              .ToList();

                var administraciones = sharePointdataResult.row
                                              .GroupBy(w => w.ows_Administracion)
                                              .OrderByDescending(w => w.Count())
                                              .Select(w => new ComboServicioDG { id = w.GetHashCode(), name = w.Key.Substring(3) })
                                              .ToList();
                RespuestaServiciosAdmin respuestaServiciosAdmin =
                    new RespuestaServiciosAdmin(anio, servicios, administraciones);

                return Ok(respuestaServiciosAdmin);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet()]
        [Route("GetServiciosAdminOpc")]
        public object GetServiciosAdminOpc(string anio, string mes, string servicio, string administraciones)
        {
            SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();

            SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
            getListItemsRequestBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
            getListItemsRequestBody.rowLimit = "1000";

            SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
            getListItemsRequest.Body = getListItemsRequestBody;

            SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;

            data sharePointdataResult = Utilerias.FromXml<data>(result.Body.GetListItemsResult.InnerXml);

            var aux = sharePointdataResult.row.ToList();

            if (anio != "null")
                aux = aux.Where(x => x.ows_campo1.ToString() == anio).ToList();
            if (mes != "null")
                aux = aux.Where(x => x.ows_campo3 == mes).ToList();
            if (servicio != "null")
                aux = aux.Where(x => x.ows_campo4 == servicio).ToList();
            if (administraciones != "null")
                aux = aux.Where(x => x.ows_Administracion.Substring(3) == administraciones).ToList();

            #region graficas
            //bar inmuebles

            var barServicios = aux
                                .GroupBy(w => w.ows_Inmueble.Substring(3))
                                .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() })
                                .ToList();

            ChartBar chartBarInmuebles = new ChartBar();
            chartBarInmuebles.Type = "Bar";
            datasetBar datasetServiciosInm = new datasetBar();
            datasetServiciosInm.Label = "Inmuebles";

            foreach (var item in barServicios)
            {
                datasetServiciosInm.Data.Add(item.Total);
                chartBarInmuebles.Labels.Add(item.Opcion);
            }

            chartBarInmuebles.Datasets.Add(datasetServiciosInm);

            //graficas
            //pie facturas
            var opFacturas = aux
                                .GroupBy(w => w.ows_Factura)
                                .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

            ChartPie chartPieFacturas = new ChartPie();
            chartPieFacturas.Type = "Pie";
            datasets datasets = new datasets();
            foreach (var o in opFacturas)
            {
                datasets.data.Add(o.Total);
                chartPieFacturas.Labels.Add(o.Opcion);
            }
            chartPieFacturas.Datasets.Add(datasets);

            //pie nota de credito
            var opNotasCredito = aux
                                    .GroupBy(w => w.ows_NotaCredito)
                                    .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

            ChartPie chartPieNC = new ChartPie();
            chartPieNC.Type = "Pie";
            datasets datasetsNC = new datasets();
            foreach (var o in opNotasCredito)
            {
                datasetsNC.data.Add(o.Total);
                chartPieNC.Labels.Add(o.Opcion);
            }
            chartPieNC.Datasets.Add(datasetsNC);

            //pie validación sat
            var opSAT = aux
                            .GroupBy(w => w.ows_ValidacionSat)
                            .Select(w => new PieTotalesFacturas { Opcion = w.Key, Total = w.Count() });

            ChartPie chartPieSAT = new ChartPie();
            chartPieSAT.Type = "Pie";
            datasets datasetSAT = new datasets();
            foreach (var o in opSAT)
            {
                datasetSAT.data.Add(o.Total);
                chartPieSAT.Labels.Add(o.Opcion);
            }
            chartPieSAT.Datasets.Add(datasetSAT);

            //pie validación DGSG
            var opDGSG = aux
                            .GroupBy(w => w.ows_EstatusDG)
                            .Select(w => new PieTotalesFacturas 
                            { 
                                Opcion = w.Key, 
                                Total = w.Count()
                            });

            ChartPie chartPieDG = new ChartPie();
            chartPieDG.Type = "Pie";
            datasets datasetDG = new datasets();
            foreach (var o in opDGSG)
            {
                datasetDG.data.Add(o.Total);
                chartPieDG.Labels.Add(o.Opcion);
            }
            chartPieDG.Datasets.Add(datasetDG);

            //linea tiempo - creados
            var listFechaCreados = aux
                                    .GroupBy(w => Convert.ToDateTime(w.ows_Created.Substring(0, 10)))
                                    .OrderBy(x => x.Key)
                                    .Select(w => new PieTotalesFacturas { Opcion = w.Key.ToString("dd/MM/yyyy"), Total = w.Count() });

            var listFechaMod = aux
                                    .GroupBy(w => Convert.ToDateTime(w.ows_Modified.Substring(0, 10)))
                                    .OrderBy(x => x.Key)
                                    .Select(w => new PieTotalesFacturas { Opcion = w.Key.ToString("dd/MM/yyyy"), Total = w.Count() });
            ChartLine lineCreados = new ChartLine();
            lineCreados.Type = "line";
            datasetLine lineDataSet = new datasetLine();
            lineDataSet.label = "Creado";
            datasetLine lineModDataSet = new datasetLine();
            lineModDataSet.label = "Modificado";

            foreach (var item in listFechaCreados)
            {
                lineDataSet.data.Add(item.Total);
                //if (!lineCreados.labels.Contains(item.Opcion))
                    lineCreados.labels.Add(item.Opcion);
            }
            foreach (var item in listFechaMod)
            {
                lineModDataSet.data.Add(item.Total);
                if (!lineCreados.labels.Contains(item.Opcion))
                    lineCreados.labels.Add(item.Opcion);
            }


            lineCreados.datasets.Add(lineDataSet);
            lineCreados.datasets.Add(lineModDataSet);
            #endregion
            //servicios por mes
            /*ows_campo4 -> servicio
             ows_Factura -> combo validación factura
            ows_campo1 -> año
            ows_campo3 -> mes
            ows_EstatusDG-> validacion DG - vista*/
            var servicios = aux
                .GroupBy(x => new
                {
                    servicio = x.ows_campo4,
                    anio = x.ows_campo1,
                    mes = x.ows_campo3
                })
                .Select(x => new ServicioPorMesValidacion()
                {
                    Anio = x.Key.anio,
                    Mes = x.Key.mes,
                    Servicio = x.Key.servicio,
                    NoInfoAdminFactura = x.Where(w => w.ows_Factura == "" || w.ows_Factura == null).Count(),
                    ValidadoAdminFactura = x.Where(w => w.ows_Factura == "Validada").Count(),
                    RechazadoAdminFactura = x.Where(w => w.ows_Factura == "Rechazada").Count(),
                    NoRepoAdminFactura = x.Where(w => w.ows_Factura == "No esta en repositorio").Count(),
                    
                    TramitadoDG = x.Where(w => w.ows_EstatusDG == "Tramitado").Count(),
                    PagadoDG = x.Where(w => w.ows_EstatusDG == "Pagado").Count(),
                    RechazadoDG = x.Where(w => w.ows_EstatusDG == "Rechazado").Count(),
                    Fecha = new DateTime(x.Key.anio, Utilerias.mesTexto(x.Key.mes), 1),
                    Total = x.Count()
                })
                .OrderByDescending(x => x.Fecha)
                .ToList();
            //List<ChartBar> listChartAux = new List<ChartBar>();
            ChartBar chartBar2 = new ChartBar();
            chartBar2.Type = "horizontalBar";
            datasetBar datasetServiciosNoInfo = new datasetBar();
            datasetBar datasetServiciosValidado = new datasetBar();
            datasetBar datasetServiciosRechazadoAdmin = new datasetBar();
            datasetBar datasetServiciosNoRepo = new datasetBar();
            datasetBar datasetServiciosPendientes = new datasetBar();
            datasetBar datasetServiciosTramitadoDG = new datasetBar();
            datasetBar datasetServiciosPagadoDG = new datasetBar();
            datasetBar datasetServiciosRechazadoDG = new datasetBar();

            datasetServiciosNoInfo.Label = "Sin información Admin.";
            datasetServiciosValidado.Label = "Validado Admin.";
            datasetServiciosRechazadoAdmin.Label = "Rechazado Admin.";
            datasetServiciosNoRepo.Label = "No está en el repositorio Admin.";
            datasetServiciosPendientes.Label = "Avance/Pendientes";
            datasetServiciosTramitadoDG.Label = "Tramitado DG";
            datasetServiciosPagadoDG.Label = "Pagado DG";
            datasetServiciosRechazadoDG.Label = "Rechazado DG";
            
            foreach (ServicioPorMesValidacion item in servicios)
            {
                //chartBar2.Labels.Add(item.Opcion);
                chartBar2.Labels.Add(item.Mes + " " + item.Anio.ToString() + " - " + item.Servicio);

                //valores
                datasetServiciosNoInfo.Data.Add(item.NoInfoAdminFactura);
                datasetServiciosRechazadoAdmin.Data.Add(item.RechazadoAdminFactura);
                datasetServiciosNoRepo.Data.Add(item.NoRepoAdminFactura);
                datasetServiciosPendientes.Data.Add((item.ValidadoAdminFactura - item.TramitadoDG - item.PagadoDG - item.RechazadoDG)<0? 0: (item.ValidadoAdminFactura - item.TramitadoDG - item.PagadoDG - item.RechazadoDG));
                datasetServiciosValidado.Data.Add(item.ValidadoAdminFactura);
                datasetServiciosTramitadoDG.Data.Add(item.TramitadoDG);
                datasetServiciosPagadoDG.Data.Add(item.PagadoDG);
                datasetServiciosRechazadoDG.Data.Add(item.RechazadoDG);
            }

            chartBar2.Datasets.Add(datasetServiciosNoInfo);
            chartBar2.Datasets.Add(datasetServiciosRechazadoAdmin);
            chartBar2.Datasets.Add(datasetServiciosNoRepo);
            chartBar2.Datasets.Add(datasetServiciosPendientes);
            //chartBar2.Datasets.Add(datasetServiciosValidado);
            //chartBar2.Datasets.Add(datasetServiciosValidadoDG);
            chartBar2.Datasets.Add(datasetServiciosTramitadoDG);
            chartBar2.Datasets.Add(datasetServiciosPagadoDG);
            chartBar2.Datasets.Add(datasetServiciosRechazadoDG);

            RespuestaServiciosAdminDetalle respuestaServiciosAdminDetalle = new RespuestaServiciosAdminDetalle();
            respuestaServiciosAdminDetalle.barInmuebles = chartBarInmuebles;
            respuestaServiciosAdminDetalle.total = aux.Count;
            respuestaServiciosAdminDetalle.chartPieFacturas = chartPieFacturas;
            respuestaServiciosAdminDetalle.chartPieNC = chartPieNC;
            respuestaServiciosAdminDetalle.chartPieSAT = chartPieSAT;
            respuestaServiciosAdminDetalle.chartPieDG = chartPieDG;
            respuestaServiciosAdminDetalle.chartLineFechas = lineCreados;
            respuestaServiciosAdminDetalle.ChartServicios = chartBar2;
            respuestaServiciosAdminDetalle.ServiciosMes = servicios;

            //suma columnas
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosNoInfo.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosValidado.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosRechazadoAdmin.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosNoRepo.Data.Sum());
            //respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosPendientes.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosTramitadoDG.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosPagadoDG.Data.Sum());
            respuestaServiciosAdminDetalle.SumaColumnas.Add(datasetServiciosRechazadoDG.Data.Sum());
            //respuestaServiciosAdminDetalle.tabla = aux;
            return respuestaServiciosAdminDetalle;
        }

        [HttpGet()]
        [Route("GetServiciosAdminId")]
        public object GetServiciosAdminId(int id)
        {
            SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();

            SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
            getListItemsRequestBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
            getListItemsRequestBody.rowLimit = "1000";

            XmlDocument document = new XmlDocument();
            document.LoadXml("<Query><Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">" + id + "</Value></Eq></Where></Query>");
            getListItemsRequestBody.query = document.DocumentElement;
            /*
     <Query>
        <Where>
            <Eq>
                <FieldRef Name="ID"/>
                <Value Type="Integer">1</Value>
            </Eq>
        </Where>
     </Query>
             */

            SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
            getListItemsRequest.Body = getListItemsRequestBody;

            SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;

            DGSG.Web.Models.data sharePointdataResult = Utilerias.FromXml<DGSG.Web.Models.data>(result.Body.GetListItemsResult.InnerXml);


            return sharePointdataResult;
        }

        //[HttpGet]
        //[Route("GetComboServicios")]
        //public RespuestaComedorCombos GetComboServicios()
        //{
        //    ComboServicioDG[] servicioDG = new ComboServicioDG[3];
        //    servicioDG[0] = new ComboServicioDG();
        //    servicioDG[1] = new ComboServicioDG();
        //    servicioDG[2] = new ComboServicioDG();
        //    servicioDG[0].id = 1;
        //    servicioDG[0].name = "Agua Potable";
        //    servicioDG[1].id = 2;
        //    servicioDG[1].name = "Agua Tratada";
        //    servicioDG[2].id = 3;
        //    servicioDG[2].name = "Luz";


        //    RespuestaComedorCombos respuesta = new RespuestaComedorCombos();
        //    respuesta.listServicio = servicioDG.ToList();
        //    return respuesta;
        //}

        [HttpGet]
        [Route("GetComedorCombos")]
        public RespuestaComedorCombos GetComedorCombos()
        {
            var query = comedorRepository.ObtenerCombos();

            List<ComboServicioDG> administraciones = query
                                                        .GroupBy(x => x.fcAdministracion)
                                                        .Select(x => new ComboServicioDG() { id = x.Key.GetHashCode(), name = x.Key })
                                                        .ToList();
            List<ComboServicioDG> servicios = query
                                            .GroupBy(x => x.fcServicio)
                                            .Select(x => new ComboServicioDG() { id = x.Key.GetHashCode(), name = x.Key })
                                            .ToList();

            RespuestaComedorCombos respuestaComedor = new RespuestaComedorCombos();
            respuestaComedor.listAdministracion = administraciones;
            respuestaComedor.listServicio = servicios;
            return respuestaComedor;
        }
        [HttpGet]
        [Route("GetComedorAdmin")]
        public List<ComboServicioDG> GetComedorAdmin(string administracion)
        {
            var query = comedorRepository.ObtenerCombos()
                                         .Where(x => x.fcAdministracion.Equals(administracion))
                                         .GroupBy(x => x.fcComedor)
                                         .Select(x => new ComboServicioDG() { id = x.GetHashCode(), name = x.Key });

            return query.ToList();
        }

        [HttpGet]
        [Route("GetDireccion")]
        public List<string> GetDireccion(string poblado)
        {
            var query = repository.GetInfoLuzBasica()
                                  .Where(x => x.fcPoblado.Equals(poblado))
                                  .GroupBy(x => x.fcDireccion)
                                  .Select(x => x.Key).ToList();
            query.Sort();
            return query;
        }
        

        [HttpGet]
        [Route("GetConsumosComedor")]
        public RespuestaComedorConsumos GetConsumosComedor(string administracion, string comedor,
                                         string servicio, string anio, string mes)
        {
            var query = comedorRepository.ObtenerCombos();

            if (administracion != "null")
                query = query.Where(x => x.fcAdministracion.Equals(administracion));
            if (comedor != "null")
                query = query.Where(x => x.fcComedor.Equals(comedor));
            if (servicio != "null")
                query = query.Where(x => x.fcServicio.Equals(servicio));
            //if (anio != "null")
            //    query = query.Where(x => x.a.Equals(administracion));
            if (mes != "null")
                query = query.Where(x => x.fcMes.Equals(mes));

            var queryServicios = query.GroupBy(x => x.fcServicio)
                                      .Select(x => new PieTotalesFacturas()
                                      {
                                          Opcion = x.Key,
                                          Total = x.Sum(e => e.fnConsumo)
                                      })
                                      .ToList();
            ChartPie chartServicios = new ChartPie();
            chartServicios.Type = "Pie";
            datasets datasets = new datasets();
            foreach (var o in queryServicios)
            {
                datasets.data.Add(o.Total);
                chartServicios.Labels.Add(o.Opcion);
            }
            chartServicios.Datasets.Add(datasets);

            //bar inmuebles
            var queryInmuebles = query
                                .GroupBy(x => new { x.fcComedor, x.fcServicio })
                                .OrderBy(x => x.Key.fcComedor)
                                .Select(x => new BarInmueblesConsumoComedor()
                                {
                                    Comedor = x.Key.fcComedor,
                                    Servicio = x.Key.fcServicio,
                                    Total = x.Sum(r => r.fnConsumo)
                                }).ToList();
            //obtener todos los comedores - servicios
            var comedores = query.GroupBy(x => x.fcComedor).OrderBy(x => x.Key).Select(x => x.Key).ToList();
            ChartBar chartBarComedores = new ChartBar();
            chartBarComedores.Type = "bar";
            //List<datasetBar> datasetServicio = new List<datasetBar>();
            chartBarComedores.Labels.AddRange(queryServicios.Select(x => x.Opcion).ToList());
            foreach (var item in comedores)
            {
                datasetBar datasetSer = new datasetBar();
                //datasetServicio = new List<datasetBar>();
                datasetSer.Label = item;

                foreach (var serv in queryServicios)
                {
                    BarInmueblesConsumoComedor barInmueblesConsumoComedor = queryInmuebles.Where(x => x.Comedor.Equals(item) && x.Servicio.Equals(serv.Opcion)).FirstOrDefault();
                    if (barInmueblesConsumoComedor != null)
                        datasetSer.Data.Add(barInmueblesConsumoComedor.Total);
                    else
                        datasetSer.Data.Add(0);
                    //datasetServicio.Add(datasetSer);
                }
                chartBarComedores.Datasets.Add(datasetSer);
            }
            //por comedor
            ChartBar chartBarC = new ChartBar();
            chartBarC.Type = "bar";
            //List<datasetBar> datasetServicio = new List<datasetBar>();
            chartBarC.Labels.AddRange(queryInmuebles.GroupBy(x => x.Comedor).Select(x => x.Key).ToList());
            foreach (var item in queryServicios)
            {
                datasetBar datasetSer = new datasetBar();
                //datasetServicio = new List<datasetBar>();
                datasetSer.Label = item.Opcion;

                foreach (var serv in comedores)
                {
                    BarInmueblesConsumoComedor barInmueblesConsumoComedor = queryInmuebles.Where(x => x.Comedor.Equals(serv) && x.Servicio.Equals(item.Opcion)).FirstOrDefault();
                    if (barInmueblesConsumoComedor != null)
                        datasetSer.Data.Add(barInmueblesConsumoComedor.Total);
                    else
                        datasetSer.Data.Add(0);
                    //datasetServicio.Add(datasetSer);
                }
                chartBarC.Datasets.Add(datasetSer);
            }
            RespuestaComedorConsumos a = new RespuestaComedorConsumos();
            a.chartPieServicios = chartServicios;
            a.TablaPieServicios = queryServicios.ToList();
            a.ChartBarComedores = chartBarComedores;
            a.ChartBarC = chartBarC;
            return a;
        }

        [HttpGet]
        [Route("GetConsumosComedorWS")]
        public ActionResult GetConsumosComedorWS(string fechaIni,
            string fechaFin,
            string comedor,
            string numExpediente)
        {
            try
            {
                WebServiceConsumosWS[] webServiceComedorRespuesta = null;

                var FechaIni = fechaIni == "null" ? DateTime.Now.AddDays(-15).ToString("dd/MM/yyyy") : Convert.ToDateTime(fechaIni).ToString("dd/MM/yyyy");
                var FechaFin = fechaFin == "null" ? DateTime.Now.ToString("dd/MM/yyyy") : Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy");

                Uri uriConsumo;
                if ((comedor == "null" || comedor == null) && (numExpediente == "null" || numExpediente == null))
                    uriConsumo = Utilerias.uriComedorConsumosPeriodo(FechaIni, FechaFin);
                else if ((comedor != "null" || comedor != null) && (numExpediente == "null" || numExpediente == null))
                    uriConsumo = Utilerias.uriComedorConsumosPeriodoComedor(FechaIni, FechaFin, comedor);
                else if ((comedor == "null" || comedor == null) && (numExpediente != "null" || numExpediente != null))
                    uriConsumo = Utilerias.uriComedorConsumosPeriodoExpediente(FechaIni, FechaFin, numExpediente);
                else
                    uriConsumo = Utilerias.uriComedorConsumosPeriodo(DateTime.Now.AddMonths(-3).ToString("dd/MM/yyyy"), DateTime.Now.ToString("dd/MM/yyyy"));

                HttpWebRequest request2 = (HttpWebRequest)WebRequest.Create(uriConsumo);
                request2.Method = "GET";
                request2.ContentType = "application/json";
                request2.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("usrComRest" + ":" + "C0m3d0rCJF"));
                HttpWebResponse webResponse2 = (HttpWebResponse)request2.GetResponse();

                if (webResponse2.StatusCode == HttpStatusCode.OK)
                {
                    using (Stream webStream = webResponse2.GetResponseStream())
                    {
                        if (webStream != null)
                        {
                            using (StreamReader responseReader = new StreamReader(webStream))
                            {
                                var response2 = responseReader.ReadToEnd();
                                webServiceComedorRespuesta = JsonConvert.DeserializeObject<WebServiceConsumosWS[]>(response2);
                                //Console.WriteLine(response2);
                                //Label1.Text = response2;
                            }
                        }
                    }
                }
                RespuestaComedorConsumosWS wS = new RespuestaComedorConsumosWS();
                if (webServiceComedorRespuesta != null)
                {
                    //group by comedores y totales
                    var comedores = webServiceComedorRespuesta
                                        .GroupBy(x => new { x.fcComedor, x.fiIdComedor })
                                        .OrderByDescending(x => x.Count())
                                        .Select(x => new { comedor = x.Key.fcComedor, total = x.Count() })
                                        .ToList();
                    wS.ListaComedores = comedores.ToList();
                    wS.TotalRegistros = comedores.Count();
                    //chart pie Comedores
                    ChartPie chartPieComedores = new ChartPie();
                    chartPieComedores.Type = "Pie";
                    datasets datasets = new datasets();
                    foreach (var o in comedores)
                    {
                        datasets.data.Add(o.total);
                        chartPieComedores.Labels.Add(o.comedor);
                    }
                    chartPieComedores.Datasets.Add(datasets);
                    wS.chartPieComedores = chartPieComedores;

                    //bar inmuebles
                    ChartBar chartBarComedores = new ChartBar();
                    chartBarComedores.Type = "horizontalBar";
                    datasetBar datasetInmueble = new datasetBar();
                    datasetInmueble.Label = "Consumos";

                    foreach (var item in comedores)
                    {
                        chartBarComedores.Labels.Add(item.comedor);
                        datasetInmueble.Data.Add(item.total);
                    }
                    chartBarComedores.Datasets.Add(datasetInmueble);
                    wS.chartBarComedores = chartBarComedores;

                    //line consumos
                    var consumosDias = webServiceComedorRespuesta
                                        .GroupBy(x => new { comedor = x.fcComedor, dia = x.fdFchConsumo.ToString("dd/MM/yyyy") })
                                        .OrderBy(x => Convert.ToDateTime(x.Key.dia))
                                        .Select(x => new
                                        {
                                            comedor = x.Key.comedor,
                                            dia = x.Key.dia,
                                            total = x.Count()
                                        })
                                        .ToList();

                    ChartLine lineConsumos = new ChartLine();
                    lineConsumos.Type = "line";
                    datasetLine lineDataSetNaucalpan = new datasetLine();
                    datasetLine lineDataSetRecluNorte = new datasetLine();
                    datasetLine lineDataSetRecluOriente = new datasetLine();
                    datasetLine lineDataSetNeza = new datasetLine();
                    datasetLine lineDataSetRevolucion = new datasetLine();
                    datasetLine lineDataSet1950 = new datasetLine();
                    datasetLine lineDataSetSede = new datasetLine();
                    datasetLine lineDataSetRecluSur = new datasetLine();
                    datasetLine lineDataSetPrisma = new datasetLine();
                    datasetLine lineDataSet2321 = new datasetLine();
                    datasetLine lineDataSetSanLazaro = new datasetLine();
                    datasetLine lineDataSetAjusco200 = new datasetLine();
                    datasetLine lineDataSetAjusco170 = new datasetLine();

                    foreach (var item in consumosDias)
                    {
                        if (!lineConsumos.labels.Contains(item.dia))
                            lineConsumos.labels.Add(item.dia.ToString());

                        switch (item.comedor)
                        {
                            case "NAUCALPAN":
                                lineDataSetNaucalpan.label = item.comedor;
                                lineDataSetNaucalpan.data.Add(item.total);
                                break;
                            case "RECLUSORIO NORTE":
                                lineDataSetRecluNorte.label = item.comedor;
                                lineDataSetRecluNorte.data.Add(item.total);

                                break;
                            case "RECLUSORIO ORIENTE":
                                lineDataSetRecluOriente.label = item.comedor;
                                lineDataSetRecluOriente.data.Add(item.total);
                                break;
                            case "NEZAHUALCOYOTL":
                                lineDataSetNeza.label = item.comedor;
                                lineDataSetNeza.data.Add(item.total);
                                break;
                            case "REVOLUCIÓN":
                                lineDataSetRevolucion.label = item.comedor;
                                lineDataSetRevolucion.data.Add(item.total);
                                break;
                            case "PERIFERICO 1950":
                                lineDataSet1950.label = item.comedor;
                                lineDataSet1950.data.Add(item.total);
                                break;
                            case "SEDE":
                                lineDataSetSede.label = item.comedor;
                                lineDataSetSede.data.Add(item.total);
                                break;
                            case "RECLUSORIO SUR":
                                lineDataSetRecluSur.label = item.comedor;
                                lineDataSetRecluSur.data.Add(item.total);
                                break;
                            case "PRISMA":
                                lineDataSetPrisma.label = item.comedor;
                                lineDataSetPrisma.data.Add(item.total);
                                break;
                            case "PERIFÉRICO 2321":
                                lineDataSet2321.label = item.comedor;
                                lineDataSet2321.data.Add(item.total);
                                break;
                            case "SAN LAZARO":
                                lineDataSetSanLazaro.label = item.comedor;
                                lineDataSetSanLazaro.data.Add(item.total);
                                break;
                            case "AJUSCO 200":
                                lineDataSetAjusco200.label = item.comedor;
                                lineDataSetAjusco200.data.Add(item.total);
                                break;
                            case "AJUSCO 170":
                                lineDataSetAjusco170.label = item.comedor;
                                lineDataSetAjusco170.data.Add(item.total);
                                break;
                            default:
                                break;
                        }
                    }

                    if (lineDataSetNaucalpan.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetNaucalpan);
                    if (lineDataSetRecluNorte.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetRecluNorte);
                    if (lineDataSetRecluOriente.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetRecluOriente);
                    if (lineDataSetNeza.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetNeza);
                    if (lineDataSet1950.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSet1950);
                    if (lineDataSetSede.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetSede);
                    if (lineDataSetRecluSur.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetRecluSur);
                    if (lineDataSetPrisma.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetPrisma);
                    if (lineDataSet2321.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSet2321);
                    if (lineDataSetSanLazaro.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetSanLazaro);
                    if (lineDataSetAjusco200.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetAjusco200);
                    if (lineDataSetAjusco170.data.Count > 0)
                        lineConsumos.datasets.Add(lineDataSetAjusco170);

                    wS.chartLineConsumos = lineConsumos;
                }

                return Ok(wS);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        // POST api/<AdministradorServController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<AdministradorServController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<AdministradorServController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
