using DGSG.Core.ViewModel.ImpresorasKonika;
using DGSG.Infraestructure.RepositoriesEF;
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
using ZXing.QrCode;

namespace DGSG.Web.Controllers
{
    public class ImpresorasKonikaController : Controller
    {
        private readonly IImpresorasRepository impresorasRepository;
        private readonly IHostingEnvironment environment;
        private readonly IHttpContextAccessor httpContextAccessor;

        public ImpresorasKonikaController(IImpresorasRepository impresorasRepository,
                                          IHostingEnvironment environment,
                                          IHttpContextAccessor httpContextAccessor)
        {
            this.impresorasRepository = impresorasRepository;
            this.environment = environment;
            this.httpContextAccessor = httpContextAccessor;
        }
        // GET: ImpresorasKonika
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Retiro()
        {
            return View();
        }

        public ActionResult Cierre()
        {
            return View();
        }

        public ActionResult Detalle(int id)
        {
            return View(impresorasRepository.detalleRetiro(id));
        }

        public ActionResult LiberacionEquipo(int id)
        {

            impresorasRepository.LiberacionEquipoFecha(id, httpContextAccessor.HttpContext.User.Identity.Name);
            return RedirectToAction("Detalle", new { id });
        }

        public ActionResult GenerarBajaOperativa(int id,
            bool contadores,
            bool borrado,
            bool retiropapel,
            bool retirocabledatos, string observaciones)
        {
            if (contadores && borrado && retiropapel)
            {
                //Actualizar informacion de resguardo
                Guid guid = Guid.NewGuid();
                impresorasRepository.ActualizarFecha(id, contadores, borrado, retiropapel, retirocabledatos, guid.ToString(), observaciones);

                return RedirectToAction("Detalle", new { id });
            }
            else
            {
                ModelState.AddModelError("", "validar checklist");
                return RedirectToAction("Detalle", new { id });
            }
        }

        public ActionResult Generarbajaoperativapdf(int id, int vista)
        {
            //Resguardo
            ImpresoraRetiro bajaOp = impresorasRepository.detalleRetiro(id);

            Spire.Doc.Document document = new Spire.Doc.Document();
            var path = Path.Combine(environment.WebRootPath, @"ResguardoBase\BajaOperativa.docx");
            document.LoadFromFile(path);

            document.Replace("||1||", bajaOp.Id.ToString(), false, true);//Folio
            if (bajaOp.FechaResguardo != null)//Fecha
                document.Replace("||2||", ((DateTime)bajaOp.FechaResguardo).ToLongDateString(), false, true);
            else
                document.Replace("||2||", DateTime.Now.ToLongDateString(), false, true);
            document.Replace("||3||", bajaOp.Domicilio.ToString(), false, true);//Domicilio
            document.Replace("||4||", bajaOp.Inmueble, false, true);//Area
            document.Replace("||5||", "Konica", false, true);//Marca
            document.Replace("||6||", bajaOp.Modelo, false, true); //Modelo
            document.Replace("||7||", bajaOp.Serie, false, true);//Serie
            document.Replace("||13||", bajaOp.Observaciones ?? "", false, true);//Observaciones

            document.Replace("||9||", bajaOp.Contadores == false ? "No" : "Si", false, true);//Observaciones
            document.Replace("||10||", bajaOp.RetiroPapel == false ? "No" : "Si", false, true);//Observaciones
            document.Replace("||11||", bajaOp.Borrado == false ? "No" : "Si", false, true);//Observaciones
            document.Replace("||12||", bajaOp.RetiroCableDatos == false ? "No" : "Si", false, true);//Observaciones

            document.Replace("||8||", bajaOp.FechaResguardo == null ? "Vista previa" : bajaOp.FechaResguardo.Value.ToLongDateString(), false, true);//fecha resguqardo baja operativa

            string QrcodeContent;
            //QR
            if (bajaOp.GuidValidacion != null)
                QrcodeContent = bajaOp.GuidValidacion + "|" + bajaOp.FechaResguardo.ToString();
            else
                QrcodeContent = "Vista previa";
            var width = 1500; // width of the Qr Code
            var height = 1500; // height of the Qr Code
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

            Table table1 = (Table)document.Sections[0].Tables[0];

            //DocPicture picture = document.Sections[0].Paragraphs[0].AppendPicture(bitmap);
            //table1.Rows[0].Cells[2].AddParagraph();
            DocPicture picture = table1.Rows[17].Cells[1].Paragraphs[0].AppendPicture(bitmap);

            //set image's position
            picture.LayoutInCell = true;

            //set image's size
            picture.Width = 150;
            picture.Height = 150;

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
                document.SaveToStream(ms1, Spire.Doc.FileFormat.PDF);
                toArray = ms1.ToArray();
            }
            return File(toArray, "application/pdf", bajaOp.Id.ToString() + ".pdf");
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
                    string folderName = "KonikaBajaOperativa";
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
                    var detalle = impresorasRepository.busquedaPorGuid(guidBdd[0]);
                    if (detalle == null)
                        return BadRequest("Baja operativa no se encuentra en la base de datos.");
                    if (detalle.fcGuidValidacion != guidBdd[0])
                        return BadRequest("PDF no corresponde a la baja operativa.");
                    if (detalle.pkRetiroImpKonika.ToString() != id.ToString())
                        return BadRequest("PDF no corresponde a la baja operativa.");

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivos.CopyTo(stream);
                    }
                    //guardar referencia en la base de datos
                    impresorasRepository.InsertArchivo(int.Parse(id), newname, fileName, httpContextAccessor.HttpContext.User.Identity.Name);
                    return RedirectToAction("Detalle", new { id });
                }
                else
                    return BadRequest("Subir archivos pdf.");
            }
            else
                return BadRequest("Seleccionar archivo");
        }

        [Route("ImpresorasKonika/ArchivoBajaOp/{guid}")]
        public ActionResult ArchivoBajaOp(string guid)
        {
            var docOp = impresorasRepository.detalleRetiroGuid(guid);

            string folderName = "KonikaBajaOperativa";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, docOp.DocBajaOperativa);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", docOp.Id.ToString() + ".pdf");
            }
            return NotFound();
        }

        public static byte[] ImageToByte2(Image img)
        {
            using (var stream = new MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

        public ActionResult ArchivoDocKonika(IFormFile archivo)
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
                    string folderName = "DocumentacionKonica";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivos.CopyTo(stream);
                    }
                    //guardar referencia en la base de datos
                    impresorasRepository.updateArchivoDocumentacionKonika(int.Parse(id), newname, fileName, httpContextAccessor.HttpContext.User.Identity.Name);
                    return RedirectToAction("Detalle", new { id });
                }
                else
                    return BadRequest("Subir archivos pdf.");
            }
            else
                return BadRequest("Seleccionar archivo");
        }

        [Route("ImpresorasKonika/ArchivoDocKon/{guid}")]
        public ActionResult ArchivoDocKon(string guid)
        {
            var docOp = impresorasRepository.detalleRetiroGuidDocumentacion(guid);

            string folderName = "DocumentacionKonica";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, docOp.ArchivoGeneralKonika);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", docOp.Id.ToString() + ".pdf");
            }
            return NotFound();
        }

        public ActionResult Editar(int id)
        {
            //validar que baja no esta liberada
            var imp = impresorasRepository.detalleRetiro(id);
            if (imp.FechaLiberacionEquipo == null)
            {
                var impE = impresorasRepository.selectEditId(id);
                return View(impE);
            }
            else
                return RedirectToAction("Detalle", new { id });
        }

        [HttpPost]
        public ActionResult EditarImp(ImpresoraEdit edit)
        {
            //validar que no esta liberado
            var imp = impresorasRepository.detalleRetiro(edit.Id);
            if (imp.FechaLiberacionEquipo == null)
            {
                int xx = impresorasRepository.editarImpB(edit);
            }
            return RedirectToAction("Detalle", new { edit.Id });
        }

        public ActionResult TableroRetiro()
        {
            return View();
        }

        public ActionResult SalidaInmueble()
        {
            return View();
        }

        public ActionResult TableroRetiroCDMX()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CierreArchivoPDF(IFormFile archivo)
        {
            try
            {
                if (Request.Form.Files.Count > 0)
                {
                    var ciudad = Request.Form["ciudad"];
                    var archivos = Request.Form.Files[0];
                    //string qrRead = DecodeFiles(archivos);
                    var fileName = archivos.FileName;
                    var contentType = archivos.ContentType;
                    var lenght = archivos.Length;

                    if (contentType == "application/pdf")
                    {
                        string folderName = "CierreKonica";
                        string webRootPath = environment.WebRootPath;
                        string newPath = Path.Combine(webRootPath, folderName);

                        if (!Directory.Exists(newPath))
                            Directory.CreateDirectory(newPath);

                        Guid guid = Guid.NewGuid();
                        string newname = guid.ToString();
                        string fullPath = Path.Combine(newPath, newname);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            archivos.CopyTo(stream);
                        }
                        //guardar referencia en BDD                    
                        return Ok(impresorasRepository.InsertCierreDoc(ciudad,
                                            newname,
                                            fileName,
                                            httpContextAccessor.HttpContext.User.Identity.Name));
                    }
                    else
                        return BadRequest("Subir archivos formato PDF.");
                }
                else
                    return BadRequest("Seleccionar archivo");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [Route("ImpresorasKonika/ArchivoCierreKon/{guid}")]
        public ActionResult ArchivoCierreKon(string guid)
        {
            //var docOp = impresorasRepository.detalleRetiroGuidDocumentacion(guid);

            string folderName = "CierreKonica";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, guid);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", guid + ".pdf");
            }
            return NotFound();
        }
    }
}