using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.ResguardoTelefonia;
using DGSG.Web.Models;
using ImageMagick;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using ZXing.QrCode;
using FileFormat = Spire.Doc.FileFormat;

namespace DGSG.Web.Controllers
{
    public class ResguardoController : Controller
    {
        private readonly IResguardoRepository resguardoRepository;
        private readonly IHostingEnvironment environment;

        public ResguardoController(IResguardoRepository resguardoRepository,
                                   IHostingEnvironment environment)
        {
            this.resguardoRepository = resguardoRepository;
            this.environment = environment;
        }
        // GET: Resguardo
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TelefoniaConvencional()
        {
            return View();
        }
        // GET: Resguardo/Detalle/5
        public ActionResult Detalle(int id)
        {
            //checar clave de inmueble para validación

            Resguardo resguardo = resguardoRepository.GetResguardoId(id);
            if (resguardo.FkPerfil != 1)
            {
                //buscar claim
                //if (!HttpContext.User.HasClaim(ClaimTypes.UserData, "vip"))
                //    return RedirectToAction("Login", "Home", new { id = resguardo.Id });
                byte[] v;
                if (!HttpContext.Session.TryGetValue("netSession", out v))
                    return RedirectToAction("Login", "Home", new { id = resguardo.Id });
            }
            return View(resguardo);
        }
        public ActionResult GenerarResguardo(int id, bool mdm, bool cambiosim)
        {
            //Actualizar informacion de resguardo
            Guid guid = Guid.NewGuid();
            resguardoRepository.ActualizarFecha(id, mdm, guid.ToString(), cambiosim);

            return RedirectToAction("Detalle", new { id });
        }
        public ActionResult Generarpdf(int id, int vista)
        {
            //Resguardo
            Resguardo resguardo = resguardoRepository.GetResguardoId(id);
            if (resguardo.FkPerfil != 1)
            {
                byte[] v;
                if (!HttpContext.Session.TryGetValue("netSession", out v))
                    return RedirectToAction("Login", "Home", new { id = resguardo.Id });
            }

            Spire.Doc.Document document = new Spire.Doc.Document();
            var path = Path.Combine(environment.WebRootPath, @"ResguardoBase\Resguardo.docx");
            document.LoadFromFile(path);

            document.Replace("||1||", resguardo.Id.ToString(), false, true);//Folio
            if (resguardo.FechaResguardo != null)//Fecha
                document.Replace("||2||", ((DateTime)resguardo.FechaResguardo).ToLongDateString(), false, true);
            else
                document.Replace("||2||", DateTime.Now.ToLongDateString(), false, true);
            document.Replace("||3||", resguardo.FkPerfil.ToString(), false, true);//Perfil
            document.Replace("||4||", resguardo.Perfil, false, true);//Paquete
            document.Replace("||5||", resguardo.NumeroDeLinea, false, true);//Numero telefonico
            document.Replace("||6||", resguardo.Clave, false, true); //clave de inmueble
            document.Replace("||7||", resguardo.NombreCompleto, false, true);//Nombre
            document.Replace("||8||", resguardo.DireccionInmueble, false, true);//dirección
            document.Replace("||9||", resguardo.Puesto, false, true);
            document.Replace("||10||", resguardo.Adscripcion, false, true);
            document.Replace("||11||", resguardo.NumeroExpediente, false, true);
            document.Replace("||12||", resguardo.NombreInmueble, false, true);
            document.Replace("||17||", resguardo.IMEI, false, true);//imei
            //SE AGREGÓ EL CAMPO SIM PARA PODER SER REEMPLAZADO EN LA PLANTILLA
            document.Replace("||99||", resguardo.SIM, false, true);

            //Acesorios
            foreach (Accesorio item in resguardo.Accesorios)
            {
                switch (item.TipoNombre)
                {
                    case "Celular":
                        document.Replace("||13||", item.Marca, false, true);
                        document.Replace("||15||", item.Modelo, false, true);
                        break;
                    case "Cargador":
                        document.Replace("||16||", "Si", false, true);
                        break;
                    case "Cable USB":
                        document.Replace("||18||", "Si", false, true);
                        break;
                    case "Pila":
                        document.Replace("||14||", "Si", false, true);
                        break;
                    default:
                        break;
                }
            }
            document.Replace("||19||", resguardo.FechaResguardo == null ? "Vista previa" : "Si", false, true);
            document.Replace("||20||", resguardo.MDM == true ? "Si" : "No", false, true);
            document.Replace("||21||", "Si", false, true);

            string QrcodeContent;
            //QR
            if (resguardo.GuidValidacion != null)
                QrcodeContent = resguardo.GuidValidacion + "|" + resguardo.FechaResguardo.ToString();
            else
                QrcodeContent = "Vista previa";
            var width = 900; // width of the Qr Code    
            var height = 900; // height of the Qr Code    
            var margin = 1;
            var qrCodeWriter = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Height = height,
                    Width = width,
                    Margin = margin
                }
            };
            var pixelData = qrCodeWriter.Write(QrcodeContent);
            // creating a bitmap from the raw pixel data; if only black and white colors are used it makes no difference    
            // that the pixel data ist BGRA oriented and the bitmap is initialized with RGB    
            var bitmap = new System.Drawing.Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            var bitmapData = bitmap.LockBits(new System.Drawing.Rectangle(0, 0, pixelData.Width, pixelData.Height), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            try
            {
                // we assume that the row stride of the bitmap is aligned to 4 byte multiplied by the width of the image    
                System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            //SE CAMBIÓ EL NÚMERO DE TABLA, BUSCANDO LA #5 en el documento
            //Table table1 = (Table)document.Sections[0].Tables[0];
            Table table1 = (Table)document.Sections[0].Tables[4];

            //DocPicture picture = document.Sections[0].Paragraphs[0].AppendPicture(bitmap);
            //table1.Rows[0].Cells[2].AddParagraph();
            //DocPicture picture = table1.Rows[20].Cells[1].Paragraphs[0].AppendPicture(bitmap);
            DocPicture picture = table1.Rows[0].Cells[1].Paragraphs[0].AppendPicture(bitmap);

            //set image's position
            //picture.AllowOverlap = true;
            picture.LayoutInCell = true;
            //picture.HorizontalPosition = 50.0F;
            //picture.VerticalPosition = 60.0F;

            //set image's size
            picture.Width = 180;
            picture.Height = 180;

            //set textWrappingStyle with image;
            //picture.TextWrappingStyle = TextWrappingStyle.Tight;


            if (vista == 2)
            {
                //create a new instance of the TextWatermark 
                TextWatermark txtWatermark = new TextWatermark();

                //set the text watermark with text string, font, color and layout.
                txtWatermark.Text = "Vista previa";
                txtWatermark.FontSize = 90;
                txtWatermark.Color = System.Drawing.Color.Blue;
                txtWatermark.Layout = WatermarkLayout.Diagonal;               

                //add the text watermark
                document.Watermark = txtWatermark;                
            }
            byte[] toArray = null;
            using (MemoryStream ms1 = new MemoryStream())
            {
                document.SaveToStream(ms1, FileFormat.PDF);
                toArray = ms1.ToArray();
            }
            return File(toArray, "application/pdf", resguardo.Id.ToString() + "_" + resguardo.NombreCompleto + ".pdf");
        }

        public ActionResult GenerarPDFResgConv(ushort id)
        {
            SharePointServiceReference.ListsSoapClient listsSoapClient = Utilerias.CreateListsSoapClient();
            SharePointServiceReference.GetListItemsRequestBody getListItemsRequestBody = new SharePointServiceReference.GetListItemsRequestBody();
            getListItemsRequestBody.listName = "EFADFF08-33C9-411C-AB61-88A54810F1C1";
            getListItemsRequestBody.rowLimit = "1000";
            SharePointServiceReference.GetListItemsRequest getListItemsRequest = new SharePointServiceReference.GetListItemsRequest();
            getListItemsRequest.Body = getListItemsRequestBody;
            SharePointServiceReference.GetListItemsResponse result = listsSoapClient.GetListItemsAsync(getListItemsRequest).Result;
            DGSG.Web.Models.Utilerias.data sharePointdataResult = Utilerias.FromXml<DGSG.Web.Models.Utilerias.data>(result.Body.GetListItemsResult.InnerXml);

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

            var resguardo = resultadoConvencional.Where(x => x.ows_IDField == id).FirstOrDefault();

            if (resguardo.ows_JUSTIFICACIONDELUSField.Contains("<div>"))
            {
                resguardo.ows_JUSTIFICACIONDELUSField.Replace("<div>", "");
            }

            if (resguardo.ows_JUSTIFICACIONDELUSField.Contains("</div>"))
            {
                resguardo.ows_JUSTIFICACIONDELUSField.Replace("</div>", "");
            }

            if (resguardo.ows_JUSTIFICACIONDELUSField.Contains("<br>"))
            {
                resguardo.ows_JUSTIFICACIONDELUSField.Replace("<br>", "");
            }


            Spire.Doc.Document document = new Spire.Doc.Document();
            var path = Path.Combine(environment.WebRootPath, @"ResguardoBase\ResguardoTelConvencional.docx");
            document.LoadFromFile(path);

            document.Replace("||1||", resguardo.ows_IDField.ToString(), false, true);//Folio
            document.Replace("||2||", DateTime.Now.ToLongDateString(), false, true);
            document.Replace("||2.1||", resguardo.ows_CUENTAField, false, true);
            document.Replace("||3||", resguardo.ows_TIPOSERVICIOField, false, true);//Perfil
            document.Replace("||4||", resguardo.ows_RedField, false, true);//Paquete
            document.Replace("||5||", resguardo.ows_TitleField.ToString(), false, true);//Numero telefonico
            document.Replace("||6||", resguardo.ows_NombredelInmuebleField, false, true); //clave de inmueble
            document.Replace("||7||", resguardo.ows_Nombre1Field, false, true);//Nombre
            document.Replace("||8||", resguardo.ows_DIRE1Field, false, true);//dirección
            document.Replace("||8.1||", resguardo.ows_COLONIAField, false, true);//dirección
            document.Replace("||8.2||", resguardo.ows_CLSCIUDADField, false, true);//dirección
            document.Replace("||8.3||", resguardo.ows_CPField.ToString(), false, true);//dirección
            document.Replace("||9||", resguardo.ows_PUESTOField, false, true);
            document.Replace("||10||", resguardo.ows_AREAField, false, true);
            document.Replace("||10.1||", resguardo.ows_JUSTIFICACIONDELUSField, false, true);
            document.Replace("||11||", resguardo.ows_NoExpedienteField, false, true);
            document.Replace("||12||", resguardo.ows_NombredelInmuebleField, false, true);


            byte[] toArray = null;
            using (MemoryStream ms1 = new MemoryStream())
            {
                document.SaveToStream(ms1, Spire.Doc.FileFormat.PDF);
                toArray = ms1.ToArray();
            }
            return File(toArray, "application/pdf", resguardo.ows_IDField.ToString() + "_" + resguardo.ows_Nombre1Field + ".pdf");
        }


        public ActionResult GenerarpdfBaja(int id)
        {
            //Resguardo BAJA
            Resguardo resguardo = resguardoRepository.GetResguardoId(id);
            if (resguardo.FkPerfil != 1)
            {
                byte[] v;
                if (!HttpContext.Session.TryGetValue("netSession", out v))
                    return RedirectToAction("Login", "Home", new { id = resguardo.Id });
            }

            Spire.Doc.Document document = new Spire.Doc.Document();
            var path = Path.Combine(environment.WebRootPath, @"ResguardoBase\ResguardoBaja.docx");
            document.LoadFromFile(path);

            document.Replace("||1||", resguardo.Id.ToString(), false, true);//Folio
            if (resguardo.FechaResguardo != null)//Fecha
                document.Replace("||2||", ((DateTime)resguardo.FechaResguardo).ToLongDateString(), false, true);
            else
                document.Replace("||2||", DateTime.Now.ToLongDateString(), false, true);
            document.Replace("||3||", resguardo.FkPerfil.ToString(), false, true);//Perfil
            document.Replace("||4||", resguardo.Perfil, false, true);//Paquete
            document.Replace("||5||", resguardo.NumeroDeLinea, false, true);//Numero telefonico
            document.Replace("||6||", resguardo.Clave, false, true); //clave de inmueble
            document.Replace("||7||", resguardo.NombreCompleto, false, true);//Nombre
            document.Replace("||8||", resguardo.DireccionInmueble, false, true);//dirección
            document.Replace("||9||", resguardo.Puesto, false, true);
            document.Replace("||10||", resguardo.Adscripcion, false, true);
            document.Replace("||11||", resguardo.NumeroExpediente, false, true);
            document.Replace("||12||", resguardo.NombreInmueble, false, true);
            document.Replace("||17||", resguardo.IMEI, false, true);//imei
            document.Replace("||19||", resguardo.FechaBaja == null ? DateTime.Now.ToLongDateString() : Convert.ToDateTime(resguardo.FechaBaja).ToLongDateString(), false, true);//fecha de baja
            document.Replace("||30||", resguardo.motivoBaja, false, true);//motivo de la baja
            //SE AGREGÓ EL CAMPO SIM PARA PODER SER REEMPLAZADO EN LA PLANTILLA
            document.Replace("||99||", resguardo.SIM, false, true);

            //Acesorios
            foreach (Accesorio item in resguardo.Accesorios)
            {
                switch (item.TipoNombre)
                {
                    case "Celular":
                        document.Replace("||13||", item.Marca, false, true);
                        document.Replace("||15||", item.Modelo, false, true);
                        break;
                    case "Cargador":
                        document.Replace("||16||", "Si", false, true);
                        break;
                    case "Cable USB":
                        document.Replace("||18||", "Si", false, true);
                        break;
                    case "Pila":
                        document.Replace("||14||", "Si", false, true);
                        break;
                    default:
                        break;
                }
            }
            document.Replace("||19||", resguardo.FechaResguardo == null ? "Vista previa" : "Si", false, true);
            document.Replace("||20||", resguardo.MDM == true ? "Si" : "No", false, true);
            document.Replace("||21||", "Si", false, true);

            string QrcodeContent;
            //QR
            if (resguardo.GuidValidacion != null)
                QrcodeContent = resguardo.GuidBaja + "|" + resguardo.FechaResguardo.ToString();
            else
                QrcodeContent = "Vista previa";
            var width = 900; // width of the Qr Code    
            var height = 900; // height of the Qr Code    
            var margin = 1;
            var qrCodeWriter = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Height = height,
                    Width = width,
                    Margin = margin
                }
            };
            var pixelData = qrCodeWriter.Write(QrcodeContent);
            // creating a bitmap from the raw pixel data; if only black and white colors are used it makes no difference    
            // that the pixel data ist BGRA oriented and the bitmap is initialized with RGB    
            var bitmap = new System.Drawing.Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            var bitmapData = bitmap.LockBits(new System.Drawing.Rectangle(0, 0, pixelData.Width, pixelData.Height), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            try
            {
                // we assume that the row stride of the bitmap is aligned to 4 byte multiplied by the width of the image    
                System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            //Table table1 = (Table)document.Sections[0].Tables[0];
            //Se cambió para que busque la tabla 5 en el documento
            Table table1 = (Table)document.Sections[0].Tables[4];

            //DocPicture picture = document.Sections[0].Paragraphs[0].AppendPicture(bitmap);
            //table1.Rows[0].Cells[2].AddParagraph();

            //Se cambió a la columna 2 
            //DocPicture picture = table1.Rows[20].Cells[1].Paragraphs[0].AppendPicture(bitmap);
            DocPicture picture = table1.Rows[0].Cells[1].Paragraphs[0].AppendPicture(bitmap);

            //set image's position
            //picture.AllowOverlap = true;
            picture.LayoutInCell = true;
            //picture.HorizontalPosition = 50.0F;
            //picture.VerticalPosition = 60.0F;

            //set image's size
            picture.Width = 180;
            picture.Height = 180;

            byte[] toArray = null;
            using (MemoryStream ms1 = new MemoryStream())
            {
                document.SaveToStream(ms1, FileFormat.PDF);
                toArray = ms1.ToArray();
            }
            return File(toArray, "application/pdf", "BAJA_" + resguardo.Id.ToString() + "_" + resguardo.NombreCompleto + ".pdf");
        }

        [HttpPost]
        public ActionResult SubirArchivoPDF(IFormFile archivo)
        {
            if (Request.Form.Files.Count > 0)
            {
                var id = Request.Form["id"];
                var archivos = Request.Form.Files[0];
                //string qrRead = DecodeFiles(archivos);
                var fileName = archivos.FileName;
                var contentType = archivos.ContentType;
                var lenght = archivos.Length;

                if (contentType == "application/pdf")
                {
                    string folderName = "ArchivosSubidos";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    //validacion con el QR del documento

                    string guidPDF = "";

                    try
                    {
                        using (Stream stream = archivos.OpenReadStream())
                        {
                            PdfDocument documemt = new PdfDocument();
                            stream.Position = 0;
                            documemt.LoadFromStream(stream);
                            Image image = documemt.SaveAsImage(0, PdfImageType.Bitmap, 300, 300);
                            documemt.Close();

                            using (var magickImage = new MagickImage(ImageToByte2(image)))
                            {
                                var magickReader = new ZXing.Magick.BarcodeReader();
                                var magickResult = magickReader.Decode(magickImage);
                                guidPDF = magickResult == null ? "" : magickResult.Text;
                                //ViewData["TextAreaResult"] = ViewData["TextAreaResult"] + "Magick: " + magickResult?.Text;
                            }
                            if (guidPDF == "")
                            {
                                documemt = new PdfDocument();
                                stream.Position = 0;
                                documemt.LoadFromStream(stream);
                                Image image2 = documemt.SaveAsImage(0);
                                documemt.Close();

                                using (var magickImage = new MagickImage(ImageToByte2(image2)))
                                {
                                    var magickReader = new ZXing.Magick.BarcodeReader();
                                    var magickResult = magickReader.Decode(magickImage);
                                    guidPDF = magickResult == null ? "" : magickResult.Text;
                                    //ViewData["TextAreaResult"] = ViewData["TextAreaResult"] + "Magick: " + magickResult?.Text;
                                }
                            }
                            if (guidPDF == "")
                            {
                                documemt = new PdfDocument();
                                stream.Position = 0;
                                documemt.LoadFromStream(stream);
                                Image image3 = documemt.SaveAsImage(0);
                                documemt.Close();

                                using (var skiaImage = SkiaSharp.SKBitmap.Decode(Utilerias.ToStream(image3, ImageFormat.Bmp)))
                                {
                                    var skiaReader = new ZXing.SkiaSharp.BarcodeReader();
                                    var skiaResult = skiaReader.Decode(skiaImage);
                                    guidPDF = skiaResult == null ? "" : skiaResult.Text;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return BadRequest("Error al leer QR");
                    }
                    if (guidPDF == "")
                        return BadRequest("Error al leer QR");

                    string[] guidBdd = guidPDF.Split('|');
                    ResguardoValidacion resguardoValidacion = resguardoRepository.resguardoValidacionGuid(guidBdd[0]);
                    if (resguardoValidacion == null)
                        return BadRequest("Resguardo no se encuentra en la base de datos.");
                    if (resguardoValidacion.GuidValidacion != guidBdd[0])
                        return BadRequest("PDF no corresponde al resguardo.");
                    if(resguardoValidacion.Id.ToString() != id.ToString())
                        return BadRequest("PDF no corresponde al resguardo.");


                    if (!Directory.Exists(newPath))
                    {
                        Directory.CreateDirectory(newPath);
                    }

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivos.CopyTo(stream);
                    }
                    //guardar referencia en la base de datos
                    resguardoRepository.InsertArchivo(int.Parse(id), fileName, contentType, Convert.ToInt32(lenght), newname);
                    return Ok(newname);
                }
                else
                    return BadRequest("Subir archivos pdf.");
            }
            else
                return BadRequest("Seleccionar archivo");
        }

        [HttpPost]
        public ActionResult SubirArchivoBajaPDF(IFormFile archivo)
        {
            if (Request.Form.Files.Count > 0)
            {
                var id = Request.Form["id"];
                var archivos = Request.Form.Files[0];
                //string qrRead = DecodeFiles(archivos);
                var fileName = archivos.FileName;
                var contentType = archivos.ContentType;
                var lenght = archivos.Length;

                if (contentType == "application/pdf")
                {
                    string folderName = "ArchivosSubidos";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    //validacion con el QR del documento
                    string guidPDF = "";
                    try
                    {
                        using (Stream stream = archivos.OpenReadStream())
                        {
                            PdfDocument documemt = new PdfDocument();
                            stream.Position = 0;
                            documemt.LoadFromStream(stream);
                            Image image = documemt.SaveAsImage(0, PdfImageType.Bitmap, 300, 300);
                            documemt.Close();

                            using (var magickImage = new MagickImage(ImageToByte2(image)))
                            {
                                var magickReader = new ZXing.Magick.BarcodeReader();
                                var magickResult = magickReader.Decode(magickImage);
                                guidPDF = magickResult == null ? "" : magickResult.Text;
                                //ViewData["TextAreaResult"] = ViewData["TextAreaResult"] + "Magick: " + magickResult?.Text;
                            }
                            if (guidPDF == "")
                            {
                                //aumentar calidad de imagen
                                documemt = new PdfDocument();
                                stream.Position = 0;
                                documemt.LoadFromStream(stream);
                                Image image2 = documemt.SaveAsImage(0);
                                documemt.Close();

                                using (var magickImage = new MagickImage(ImageToByte2(image2)))
                                {
                                    var magickReader = new ZXing.Magick.BarcodeReader();
                                    var magickResult = magickReader.Decode(magickImage);
                                    guidPDF = magickResult == null ? "" : magickResult.Text;
                                    //ViewData["TextAreaResult"] = ViewData["TextAreaResult"] + "Magick: " + magickResult?.Text;
                                }
                            }
                            if (guidPDF == "")
                            {
                                //aumentar calidad de imagen
                                documemt = new PdfDocument();
                                stream.Position = 0;
                                documemt.LoadFromStream(stream);
                                Image image3 = documemt.SaveAsImage(0);
                                documemt.Close();

                                using (var skiaImage = SkiaSharp.SKBitmap.Decode(Utilerias.ToStream(image3, ImageFormat.Bmp)))
                                {
                                    var skiaReader = new ZXing.SkiaSharp.BarcodeReader();
                                    var skiaResult = skiaReader.Decode(skiaImage);
                                    guidPDF = skiaResult == null ? "" : skiaResult.Text;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return BadRequest("Error al leer QR");
                    }
                    if (guidPDF == "")
                        return BadRequest("Error al leer QR");

                    string[] guidBdd = guidPDF.Split('|');
                    //Validación resguardo de baja
                    ResguardoValidacion resguardoValidacion = resguardoRepository.resguardoBajaValidacionGuid(guidBdd[0]);
                    if (resguardoValidacion == null)
                        return BadRequest("Resguardo no se encuentra en la base de datos.");
                    if (resguardoValidacion.GuidValidacion != guidBdd[0])
                        return BadRequest("PDF no corresponde al resguardo.");
                    if (resguardoValidacion.Id.ToString() != id.ToString())
                        return BadRequest("PDF no corresponde al resguardo de baja.");


                    if (!Directory.Exists(newPath))
                    {
                        Directory.CreateDirectory(newPath);
                    }

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivos.CopyTo(stream);
                    }
                    //guardar referencia en la base de datos
                    resguardoRepository.InsertArchivoBaja(int.Parse(id), fileName, newname);
                    return Ok(newname);
                }
                else
                    return BadRequest("Subir archivos pdf.");
            }
            else
                return BadRequest("Seleccionar archivo");
        }

        [Route("Resguardo/Archivo/{guid}")]
        public ActionResult Archivo(string guid)
        {
            ArchivoTelefonia archivoTelefonia = resguardoRepository.BuscarGuid(guid);

            string folderName = "ArchivosSubidos";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, archivoTelefonia.Guid);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", archivoTelefonia.NombreOriginal);
            }
            return NotFound();
        }

        [Route("Resguardo/ArchivoBaja/{guid}")]
        public ActionResult ArchivoBaja(string guid)
        {
            ArchivoTelefonia archivoTelefonia = resguardoRepository.BuscarGuidBaja(guid);
            if (archivoTelefonia == null)
                return NotFound();
            string folderName = "ArchivosSubidos";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, archivoTelefonia.Guid);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", archivoTelefonia.NombreOriginal);
            }
            return NotFound();
        }

        // GET: Resguardo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Resguardo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Resguardo/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Resguardo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Resguardo/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Resguardo/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public static byte[] ImageToByte2(Image img)
        {
            using (var stream = new MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

    }
}