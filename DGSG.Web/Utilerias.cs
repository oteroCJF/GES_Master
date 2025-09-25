using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Xml.Serialization;

namespace DGSG.Web
{
    public static class Utilerias
    {
        public static string GetSpecificClaim(ClaimsIdentity claimsIdentity, string claimType)
        {
            var claim = claimsIdentity.Claims.FirstOrDefault(x => x.Type == claimType);

            return (claim != null) ? claim.Value : string.Empty;
        }

        public static Stream ToStream(Image image, ImageFormat format)
        {
            var stream = new MemoryStream();
            image.Save(stream, format);
            stream.Position = 0;
            return stream;
        }

        public static string IsSelected(this IHtmlHelper htmlHelper, string controllers, string actions, string cssClass = "nav-item active")
        {
            string currentAction = htmlHelper.ViewContext.RouteData.Values["action"] as string;
            string currentController = htmlHelper.ViewContext.RouteData.Values["controller"] as string;

            IEnumerable<string> acceptedActions = (actions ?? currentAction).Split(',');
            IEnumerable<string> acceptedControllers = (controllers ?? currentController).Split(',');

            return acceptedActions.Contains(currentAction) && acceptedControllers.Contains(currentController) ?
                cssClass : "nav-item";
        }

        public static HelperResult RenderContextAsInput(IHtmlHelper helper, object model)
        {
            return new HelperResult(async writer =>
            {
                writer.Write(
                    "<input type='hidden' id='_vueElement' value='"
                    + System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model)))
                    + "' />");
            });
        }

        public static SharePointServiceReference.ListsSoapClient CreateListsSoapClient()
        {
            var basicHttpBinding = new BasicHttpBinding
            {
                CloseTimeout = new TimeSpan(00, 5, 00),
                OpenTimeout = new TimeSpan(00, 5, 00),
                ReceiveTimeout = new TimeSpan(00, 5, 00),
                SendTimeout = new TimeSpan(00, 5, 00),
                TextEncoding = Encoding.UTF8,
                MaxReceivedMessageSize = int.MaxValue,
                MaxBufferSize = int.MaxValue,
                Security =
            {
                Mode = BasicHttpSecurityMode.TransportCredentialOnly
            },
                ReaderQuotas =
            {
                MaxArrayLength = int.MaxValue,
                MaxBytesPerRead = int.MaxValue,
                MaxStringContentLength = int.MaxValue
            }
            };

            basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;

            var url = string.Format("{0}/_vti_bin/Lists.asmx", "http://cjfspweb/dgsg/DAS2020");
            var address = new EndpointAddress(url);

            var listsSoapClient = new SharePointServiceReference.ListsSoapClient(basicHttpBinding, address);

            listsSoapClient.ClientCredentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Delegation;
            listsSoapClient.ChannelFactory.Credentials.Windows.ClientCredential = new NetworkCredential("dasdgsg", "Temporal2019", "cjf");
            //listsSoapClient.ChannelFactory.Credentials.Windows.AllowNtl = true;
            return listsSoapClient;
        }


        public static T FromXml<T>(String xml)
        {
            T returnedXmlClass = default(T);
            using (TextReader reader = new StringReader(xml))
            {
                returnedXmlClass =
                    (T)new XmlSerializer(typeof(T)).Deserialize(reader);
            }
            return returnedXmlClass;
        }

        public static Uri uriComedorConsumosPeriodo(string fechaIni,
            string fechaFin)
        {
            return new Uri("http://cjfappsintr.cjf.gob.mx/WSComedorCJF/api/Consumos/" +
                "GetConsumosPeriodo?FechaIni=" + fechaIni +
                "&FechaFin=" + fechaFin);
        }
        public static Uri uriComedorConsumosPeriodoComedor(string fechaIni,
            string fechaFin,
            string comedor)
        {
            return new Uri("http://cjfappsintr.cjf.gob.mx/WSComedorCJF/api/Consumos/" +
                "GetConsumosPeriodoComedor?FechaIni=" + fechaIni +
                "&FechaFin=" + fechaFin +
                "&iComedor=" + comedor);
        }
        public static Uri uriComedorConsumosPeriodoExpediente(string fechaIni,
            string fechaFin,
            string expediente)
        {
            return new Uri("http://cjfappsintr.cjf.gob.mx/WSComedorCJF/api/Consumos/" +
                "GetConsumosPeriodoComedor?FechaIni=" + fechaIni +
                "&FechaFin=" + fechaFin +
                "&iExpediente=" + expediente);
        }
        //url consumos sin subsidio y descuento 100%
        public static Uri uriConsumosTicketsPeriodo(string fechaIni,
                            string fechaFin)
        {
            return new Uri("http://cjfappsintr.cjf.gob.mx/WSComedorCJF/api/Tickets/" +
                "GetTicketsPeriodo?FechaIni=" + fechaIni +
                "&FechaFin=" + fechaFin);
        }
        public static Uri uriConsumosTicketsComedorPeriodo(string fechaIni,
                            string fechaFin,string comedor)
        {
            return new Uri("http://cjfappsintr.cjf.gob.mx/WSComedorCJF/api/Tickets/" +
                "GetTicketsPeriodoComedor?FechaIni=" + fechaIni +
                "&FechaFin=" + fechaFin +
                "&iComedor=" + comedor);
        }

        public static string UsuarioDominio(string name) 
        {
            return name.Substring(4);//Dominio CJF - 4    Oscar - 16
            //return "oiguerrero";

        }

        public static int mesTexto(string mes)
        {
            switch (mes)
            {
                case "Enero":
                    return 1;
                case "Febrero":
                    return 2;
                case "Marzo":
                    return 3;
                case "Abril":
                    return 4;
                case "Mayo":
                    return 5;
                case "Junio":
                    return 6;
                case "Julio":
                    return 7;
                case "Agosto":
                    return 8;
                case "Septiembre":
                    return 9;
                case "Octubre":
                    return 10;
                case "Noviembre":
                    return 11;
                case "Diciembre":
                    return 12;
                default:
                    return 0;
            }
        }
    }
}