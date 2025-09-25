using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models;
using DGSG.Web.Models.Graficas;
using DGSG.Web.Models.Views.Director;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Xml.Serialization;
using ZXing;

namespace DGSG.Web.Controllers.api
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DirectorController : ControllerBase
    {
        private readonly IDirectorRepository repository;

        public DirectorController(IDirectorRepository repository)
        {
            this.repository = repository;
        }



        // GET: api/Director
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet]
        [Route("GetInventarioDirector")]
        public IActionResult getInventarioDirector()
        {
            try
            {
                return Ok(repository.GetInventarioDirector(Utilerias.UsuarioDominio(User.Identity.Name)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        public static T DeserializeXMLFileToObject<T>(string XmlFilename)
        {
            T returnObject = default(T);
            var dewsdc = XmlFilename.Substring(260);
            if (string.IsNullOrEmpty(XmlFilename)) return default(T);

            StreamReader xmlStream = new StreamReader(XmlFilename);
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            returnObject = (T)serializer.Deserialize(xmlStream);
            
            return returnObject;
        }



        [HttpGet]
        [Route("GetParametrosBusqueda")]
        public RespuestaFacturas GetFacturas()
        {
            SharePointServiceReference.ListsSoapClient soap = Utilerias.CreateListsSoapClient();
            SharePointServiceReference.GetListItemsRequestBody listReqBody = new SharePointServiceReference.GetListItemsRequestBody();
            listReqBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
            listReqBody.rowLimit = "1000";

            SharePointServiceReference.GetListItemsRequest listReq = new SharePointServiceReference.GetListItemsRequest();
            listReq.Body = listReqBody;
            SharePointServiceReference.GetListItemsResponse resultado = soap.GetListItemsAsync(listReq).Result;
            DGSG.Web.Models.data sharePointDataResult = Utilerias.FromXml<DGSG.Web.Models.data>(resultado.Body.GetListItemsResult.InnerXml);
            
            
            //string vfr = resultado.Body.GetListItemsResult.InnerXml;

            //XmlSerializer serializer = new XmlSerializer(typeof(DGSG.Web.Models.data));
            //using (TextReader reader = new StringReader(vfr))
            //{
            //    DGSG.Web.Models.data result = (DGSG.Web.Models.data)serializer.Deserialize(reader);
            //}

            //var sharePointDataResult = DeserializeXMLFileToObject<DGSG.Web.Models.data>(vfr);






            var inmuebles = repository.DirectorInmublesRelacionados(Utilerias.UsuarioDominio(User.Identity.Name));
            //var inmuebles = repository.DirectorInmublesRelacionados("oiguerrero");

            ResultadoSharePoint[] resultSharePoint = new ResultadoSharePoint[sharePointDataResult.ItemCount];

            for (int i = 0; i < inmuebles.Count; i++)
            {
                for (int j = 0; j < sharePointDataResult.row.Length; j++)
                {
                    if (inmuebles[i].IdInmueble == repository.Pertenece(sharePointDataResult.row[j].ows_Inmueble))
                    {
                        resultSharePoint[j] = new ResultadoSharePoint();
                        resultSharePoint[j].ows_campo1Field = sharePointDataResult.row[j].ows_campo1;
                        resultSharePoint[j].ows_campo3Field = sharePointDataResult.row[j].ows_campo3;
                        resultSharePoint[j].ows_campo4Field = sharePointDataResult.row[j].ows_campo4;
                        resultSharePoint[j].ows_InmuebleField = sharePointDataResult.row[j].ows_Inmueble;
                        resultSharePoint[j].ows_FacturaField = sharePointDataResult.row[j].ows_Factura;
                        resultSharePoint[j].ows_EstatusDGField = sharePointDataResult.row[j].ows_EstatusDG;
                    }
                }
            }

            resultSharePoint = resultSharePoint.Where(x => x != null).ToArray();

            var resultadoFiltrado = resultSharePoint.AsQueryable();

            var primavera = resultadoFiltrado
                .GroupBy(x => x.ows_campo1Field)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key).ToList();

            var mes = resultadoFiltrado
                .GroupBy(x => x.ows_campo3Field)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key).ToList();

            var mesorden = mes.Select(x => new { Name = x, Sort = DateTime.ParseExact(x, "MMMM", CultureInfo.CurrentCulture) })
                .OrderBy(x => x.Sort.Month)
                .Select(x => x.Name)
                .ToList();

            var servicios = resultadoFiltrado
                .GroupBy(x => x.ows_campo4Field)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key).ToList();

            //var estatus = resultadoFiltrado
            //    .GroupBy(x => x.ows_EstatusDGField)
            //    .OrderBy(x => x.Count())
            //    .Select(x => x.Key).ToList();

            //for (int i = 0; i < estatus.Count; i++)
            //{
            //    if (estatus[i] == null)
            //    {
            //        estatus[i] = "Desconocido";
            //    }
            //}

            var estatus = resultadoFiltrado
                .GroupBy(x => x.ows_FacturaField)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            var awerty = resultadoFiltrado
                .GroupBy(x => x.ows_FacturaField)
                .OrderBy(x => x.Count());

            var idinmueble = resultadoFiltrado
                .GroupBy(x => x.ows_InmuebleField)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key).ToList();

            var Facturas = resultadoFiltrado.GroupBy(x => x.ows_FacturaField)
                .Select(x => new PayTotalesFactura { Opcion = x.Key, Total = x.Count() });

            var facturasfiltro = resultadoFiltrado.GroupBy(x => x.ows_FacturaField);
            var validadas = facturasfiltro.Where(x => x.Key == "Validada").Select(r => new PayTotalesFactura { Opcion = r.Key, Total = r.Count() }).ToList();
            var rechazadas = facturasfiltro.Where(x => x.Key == "Rechazada").Select(r => new PayTotalesFactura { Opcion = r.Key, Total = r.Count() }).ToList();
            var noEnRepo = facturasfiltro.Where(x => x.Key == "No esta en repositorio").Select(r => new PayTotalesFactura { Opcion = r.Key, Total = r.Count() }).ToList();

            int validas = 0;
            if (validadas.Count == 0)
            {
                validas = 0;
            }
            else
            {
                validas = validadas[0].Total;
            }
            int noenrep = 0;
            if (noEnRepo.Count == 0)
            {
                noenrep = 0;
            }
            else
            {
                noenrep = noEnRepo[0].Total;
            }
            int rechazo = 0;
            if (rechazadas.Count == 0)
            {
                rechazo = 0;
            }
            else
            {
                rechazo = rechazadas[0].Total;
            }


            ChartPie grafica = new ChartPie();
            grafica.Type = "Pie";
            datasets datasets = new datasets();
            foreach (var a in Facturas)
            {
                datasets.data.Add(a.Total);
                grafica.Labels.Add(a.Opcion);
            }
            grafica.Datasets.Add(datasets);


            RespuestaFacturas respuesta = new RespuestaFacturas(primavera, mesorden, servicios, resultadoFiltrado.Count(), validas, rechazo, noenrep, grafica, estatus);
            return respuesta;
        }


        [HttpGet()]
        [Route("BuscarResultados")]
        public object BuscarResultados(string primavera, string mes, string servicio, string estatusDGSG)
        {
            SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();
            
            SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
            getListItemsRequestBody.listName = "E7011EA9-FAF2-4279-9EC3-1097C0A1DD08";
            getListItemsRequestBody.rowLimit = "5000";

            SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
            getListItemsRequest.Body = getListItemsRequestBody;
            
            SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;
            
            DGSG.Web.Models.data sharePointdataResult = Utilerias.FromXml<DGSG.Web.Models.data>(result.Body.GetListItemsResult.InnerXml);

            //var inmuebles = repository.DirectorInmublesRelacionados("oiguerrero");
            var inmuebles = repository.DirectorInmublesRelacionados(Utilerias.UsuarioDominio(User.Identity.Name));

            ResultadoSharePoint[] resultSharePoint = new ResultadoSharePoint[sharePointdataResult.ItemCount];

            for (int i = 0; i < inmuebles.Count; i++)
            {
                for (int j = 0; j < sharePointdataResult.row.Length; j++)
                {
                    if (inmuebles[i].IdInmueble == repository.Pertenece(sharePointdataResult.row[j].ows_Inmueble))
                    {
                        resultSharePoint[j] = new ResultadoSharePoint();
                        resultSharePoint[j].ows_campo1Field = sharePointdataResult.row[j].ows_campo1;
                        resultSharePoint[j].ows_campo3Field = sharePointdataResult.row[j].ows_campo3;
                        resultSharePoint[j].ows_campo4Field = sharePointdataResult.row[j].ows_campo4;
                        resultSharePoint[j].ows_InmuebleField = sharePointdataResult.row[j].ows_Inmueble;
                        resultSharePoint[j].ows_FacturaField = sharePointdataResult.row[j].ows_Factura;
                        resultSharePoint[j].ows_FechaEnvioField = sharePointdataResult.row[j].ows_FechaEnvio;
                        resultSharePoint[j].ows_NotaCreditoField = sharePointdataResult.row[j].ows_NotaCredito;
                        resultSharePoint[j].ows_EstatusDGField = sharePointdataResult.row[j].ows_EstatusDG;
                    }
                }
            }

            resultSharePoint = resultSharePoint.Where(x => x != null).ToArray();

            var resultadoFiltrado = resultSharePoint.ToList();

            for (int i = 0; i < resultadoFiltrado.Count; i++)
            {
                if (resultadoFiltrado[i].ows_EstatusDGField == null)
                {
                    resultadoFiltrado[i].ows_EstatusDGField = "Desconocido";
                }
            }

            if (primavera != "null")
                resultadoFiltrado = resultadoFiltrado.Where(x => x.ows_campo1Field.ToString() == primavera).ToList();
            if (mes != "null")
                resultadoFiltrado = resultadoFiltrado.Where(x => x.ows_campo3Field.ToString() == mes).ToList();
            if (servicio != "null")
                resultadoFiltrado = resultadoFiltrado.Where(x => x.ows_campo4Field.ToString() == servicio).ToList();
            if (estatusDGSG != "null")
                resultadoFiltrado = resultadoFiltrado.Where(x => x.ows_FacturaField.ToString() == estatusDGSG).ToList();

            var graficavert = resultadoFiltrado
                .GroupBy(x => x.ows_InmuebleField.Substring(3))
                .Select(x => new PayTotalesFactura
                {
                    Opcion = x.Key, //nombre del inmueble
                    Total = x.Count() //numero de coincidencias
                }).ToList();

            ChartBar chartBar = new ChartBar();
            chartBar.Type = "Bar";
            datasetBar datasetServicios = new datasetBar();
            datasetServicios.Label = "Facturas por Inmueble";

            foreach (var item in graficavert)
            {
                datasetServicios.Data.Add(item.Total);
                chartBar.Labels.Add(item.Opcion);
            }
            chartBar.Datasets.Add(datasetServicios);

            var resultSinBasura = resultadoFiltrado;
            for (int i = 0; i < resultSinBasura.Count; i++)
            {
                if (resultSinBasura[i].ows_FechaEnvioField != null)
                {
                    resultSinBasura[i].ows_FechaEnvioField = resultSinBasura[i].ows_FechaEnvioField.Substring(0, 11);
                }
                resultSinBasura[i].ows_InmuebleField = WT(resultSinBasura[i].ows_InmuebleField);
            }

            var graficahor = resultadoFiltrado
                .GroupBy(x => x.ows_FacturaField)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();
            ChartBar horizontal = new ChartBar();
            horizontal.Type = "horizontalBar";
            foreach (var item in graficahor)
            {
                datasetBar datasetBar = new datasetBar();
                datasetBar.Label = item;
                horizontal.Datasets.Add(datasetBar);
            }


            RespuestaFacturasDetalle respuestaFD = new RespuestaFacturasDetalle();
            respuestaFD.barInmuebles = chartBar;
            respuestaFD.total = resultadoFiltrado.Count;
            respuestaFD.tabla = resultSinBasura;

            return respuestaFD;
        }

        public string WT(string cadena)
        {
            int i;
            for (i = 0; i <= cadena.Length; i++)
            {
                if (cadena[i] == '#')
                {
                    break;
                }
            }

            cadena = cadena.Substring(i + 1);
            return cadena;
        }
    }
}
