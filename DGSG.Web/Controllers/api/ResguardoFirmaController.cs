using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.ResguardoTelefonia;
using DGSG.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Hosting;
using System;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Pdf;
using Spire.Pdf.Graphics;


namespace DGSG.Web.Controllers.api
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ResguardoFirmaController : ControllerBase
    {
        private readonly IResguardoRepository repository;
        private readonly IHostingEnvironment environment;

        public ResguardoFirmaController(IResguardoRepository repository,
                                        IHostingEnvironment environment)
        {
            this.repository = repository;
            this.environment = environment;
        }

        [HttpGet("Busqueda/{text}")]
        public IEnumerable<BusquedaResguardo> BusquedaResg(string text)
        {
            return repository.busqueda(text);
        }

        
        [HttpGet()]
        [Route("BuscarResultados/{text}")]
        public IEnumerable<ResultadoConvencionalSharePoint> BuscarResultados(string text)
        {
            SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();
            SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
            getListItemsRequestBody.listName = "EFADFF08-33C9-411C-AB61-88A54810F1C1";
            getListItemsRequestBody.rowLimit = "1000";
            SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
            getListItemsRequest.Body = getListItemsRequestBody;
            SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;
            DGSG.Web.Models.Utilerias.data sharePointdataResult = Utilerias.FromXml<DGSG.Web.Models.Utilerias.data>(result.Body.GetListItemsResult.InnerXml);


            string xml = result.Body.GetListItemsResult.InnerXml;
            DGSG.Web.Models.Utilerias.data sharePointdataResult2;
            var serializador = new XmlSerializer(typeof(DGSG.Web.Models.Utilerias.data));
            using (TextReader reader = new StringReader(xml))
            {
                sharePointdataResult2 = (DGSG.Web.Models.Utilerias.data)serializador.Deserialize(reader);
            }


            ResultadoConvencionalSharePoint[] resultadoConvencional = new ResultadoConvencionalSharePoint[sharePointdataResult.row.Length];
            for (int i = 0; i < sharePointdataResult.row.Length; i++)
            {
                resultadoConvencional[i] = new ResultadoConvencionalSharePoint();
                resultadoConvencional[i].ows_IDField = sharePointdataResult.row[i].ows_ID;
                resultadoConvencional[i].ows_TitleField = sharePointdataResult.row[i].ows_Title;
                resultadoConvencional[i].ows_CUENTAField = sharePointdataResult.row[i].ows_CUENTA;
                resultadoConvencional[i].ows_PERTENECEAField = sharePointdataResult.row[i].ows_PERTENECEA;
                resultadoConvencional[i].ows_TIPOSERVICIOField = sharePointdataResult.row[i].ows_TIPOSERVICIO;
                resultadoConvencional[i].ows_CAPACIDADINFINITUMField = sharePointdataResult.row[i].ows_CAPACIDADINFINITUM;
                resultadoConvencional[i].ows_Nombre1Field = sharePointdataResult.row[i].ows_Nombre1;
                resultadoConvencional[i].ows_DIRE1Field = sharePointdataResult.row[i].ows_DIRE1;
                resultadoConvencional[i].ows_COLONIAField = sharePointdataResult.row[i].ows_COLONIA;
                resultadoConvencional[i].ows_CPField = sharePointdataResult.row[i].ows_CP;
                resultadoConvencional[i].ows_CLSCIUDADField = sharePointdataResult.row[i].ows_CLSCIUDAD;
                resultadoConvencional[i].ows_CLSCIUD2Field = sharePointdataResult.row[i].ows_CLSCIUD2;
                resultadoConvencional[i].ows_FECHAALTAField = sharePointdataResult.row[i].ows_FECHAALTA;
                resultadoConvencional[i].ows_ESTATUSField = sharePointdataResult.row[i].ows_ESTATUS;
                resultadoConvencional[i].ows_PUESTOField = sharePointdataResult.row[i].ows_PUESTO;
                resultadoConvencional[i].ows_AREAField = sharePointdataResult.row[i].ows_AREA;
                resultadoConvencional[i].ows_AdministracionField = sharePointdataResult.row[i].ows_Administracion;
                if (sharePointdataResult.row[i].ows_USUARIOQUETIENE_x0 == null)
                {
                    resultadoConvencional[i].ows_USUARIOQUETIENE_x0Field = "No Identificado";
                }
                else
                {
                    resultadoConvencional[i].ows_USUARIOQUETIENE_x0Field = sharePointdataResult.row[i].ows_USUARIOQUETIENE_x0;
                }
                resultadoConvencional[i].ows_JUSTIFICACIONDELUSField = sharePointdataResult.row[i].ows_JUSTIFICACIONDELUS;
                resultadoConvencional[i].ows_CONFIRMACIONDEESTAField = sharePointdataResult.row[i].ows_CONFIRMACIONDEESTA;
                resultadoConvencional[i].ows_ModifiedField = sharePointdataResult.row[i].ows_Modified;
                resultadoConvencional[i].ows_EditorField = sharePointdataResult.row[i].ows_Editor;
                resultadoConvencional[i].ows__ModerationStatusField = sharePointdataResult.row[i].ows__ModerationStatus;
                resultadoConvencional[i].ows__LevelField = sharePointdataResult.row[i].ows__Level;
                resultadoConvencional[i].ows_UniqueIdField = sharePointdataResult.row[i].ows_UniqueId;
                resultadoConvencional[i].ows_FSObjTypeField = sharePointdataResult.row[i].ows_FSObjType;
                resultadoConvencional[i].ows_FileRefField = sharePointdataResult.row[i].ows_FileRef;
                resultadoConvencional[i].ows_MetaInfoField = sharePointdataResult.row[i].ows_MetaInfo;
                resultadoConvencional[i].ows_owshiddenversionField = sharePointdataResult.row[i].ows_owshiddenversion;
                resultadoConvencional[i].ows_CreatedField = sharePointdataResult.row[i].ows_Created;
                resultadoConvencional[i].ows_PermMaskField = sharePointdataResult.row[i].ows_PermMask;
                resultadoConvencional[i].ows_NombredelInmuebleField = sharePointdataResult.row[i].ows_NombredelInmueble;
                resultadoConvencional[i].ows_RedField = sharePointdataResult.row[i].ows_Red;
                resultadoConvencional[i].ows_NoExpedienteField = sharePointdataResult.row[i].ows_Expediente;
            }

            var fwesfd = resultadoConvencional.Where(x => x.ows_USUARIOQUETIENE_x0Field.Contains(text));
            var ordenado = resultadoConvencional.GroupBy(x => x.ows_USUARIOQUETIENE_x0Field);
            var filtrado = ordenado.Where(x => x.Key.Contains(text));
            //return xml;            
            return fwesfd.ToList();
        }
    }
}

