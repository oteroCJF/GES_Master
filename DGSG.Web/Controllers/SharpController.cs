using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF.Sharp;
using DGSG.Infraestructure.RepositoriesEF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace DGSG.Web.Controllers
{
    [Authorize]
    public class SharpController : Controller
    {        
        private readonly ISharpRepository sharpRepository;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IHostingEnvironment environment;

        public SharpController(ISharpRepository sharpRepository, 
                               IHttpContextAccessor httpContextAccessor,
                               IHostingEnvironment environment)
        {
            this.sharpRepository = sharpRepository;
            this.httpContextAccessor = httpContextAccessor;
            this.environment = environment;
        }

        // GET: Sharp
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TableroSharp()
        {
            return View();
        }

        public ActionResult Busqueda()
        {
            return View();
        }

        public ActionResult RegistroAdministracion(int id)
        {
            var i = sharpRepository.DetalleId(id);

            DateTime fechaDic = new DateTime(2019, 12, 01);
            DateTime fechaActual = DateTime.Now;

            while (DateTime.Compare(fechaDic, fechaActual) <= 0)
            {
                i.ContadorXmes.Add(sharpRepository.contadorXmesAdministracion(i.pkImpresora, fechaDic));
                fechaDic = fechaDic.AddMonths(1);
            }

            return View(i);
        }

        public ActionResult RegistroSharp(int id)
        {
            var i = sharpRepository.DetalleId(id);

            DateTime fechaDic = new DateTime(2019, 12, 01);
            DateTime fechaActual = DateTime.Now;

            while (DateTime.Compare(fechaDic, fechaActual) <= 0)
            {
                ContadorMes m = sharpRepository.contadorXmes(i.pkImpresora, fechaDic);
                i.ContadorXmes.Add(m);

                fechaDic = fechaDic.AddMonths(1);
            }

            return View(i);
        }

        public ActionResult Detalle(int id)
        {
            var i = sharpRepository.DetalleId(id);

            DateTime fechaDic = new DateTime(2019, 12, 01);
            DateTime fechaActual = DateTime.Now;

            while (DateTime.Compare(fechaDic, fechaActual) <= 0)
            {
                ContadorMes m = sharpRepository.contadorXmes(i.pkImpresora, fechaDic);
                i.ContadorXmes.Add(m);

                fechaDic = fechaDic.AddMonths(1);
            }

            return View(i);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult registrarConteo(IFormCollection collection)
        {
            try
            {
                int id = Convert.ToInt32(collection["fkImpresora"]);
                if (collection.Files.Count > 0 &&
                    //Convert.ToInt32(collection["item.fnContadorMono"]) != 0 &&
                    //Convert.ToInt32(collection["item.fnContadorColor"]) != 0
                    Convert.ToDateTime(collection["fdContador"]) != null
                    )
                {
                    DateTime fdContador = Convert.ToDateTime(collection["fdContador"]);
                    DateTime fdDocumentoCargado = Convert.ToDateTime(collection["fdDocumentoCargado"]);
                    //int fnContador = Convert.ToInt32(collection["item.fnContador"]);
                    int fnContadorMono = Convert.ToInt32(collection["fnContadorMono"]);
                    int fnContadorColor = Convert.ToInt32(collection["fnContadorColor"]);
                    int fnContadorDlupex = Convert.ToInt32(collection["fnContadorDuplex"]);
                    var archivoContador = collection.Files[0];

                    //archivo pdf
                    //var fileName = archivoContador.FileName;
                    string folderName = @"Sharp\Contador";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivoContador.CopyTo(stream);
                    }

                    sharpRepository.registrarContadorXmes(id, newname, archivoContador.FileName,
                        fdContador, 0, fnContadorMono, 
                        fnContadorColor,
                        Convert.ToInt32(archivoContador.Length), 
                        fdDocumentoCargado, 
                        httpContextAccessor.HttpContext.User.Identity.Name, fnContadorDlupex);
                }
                return RedirectToAction("RegistroSharp", new { id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult registrarAdminConteo(IFormCollection collection)
        {
            try
            {
                int id = Convert.ToInt32(collection["fkImpresora"]);
                if (collection.Files.Count > 0 &&
                    //Convert.ToInt32(collection["item.fnContadorMono"]) != 0 &&
                    //Convert.ToInt32(collection["item.fnContadorColor"]) != 0
                    Convert.ToDateTime(collection["fdContador"]) != null
                    )
                {
                    DateTime fdContador = Convert.ToDateTime(collection["fdContador"]);
                    DateTime fdDocumentoCargado = Convert.ToDateTime(collection["fdDocumentoCargado"]);
                    //int fnContador = Convert.ToInt32(collection["item.fnContador"]);
                    int fnContadorMono = Convert.ToInt32(collection["fnContadorMono"]);
                    int fnContadorColor = Convert.ToInt32(collection["fnContadorColor"]);
                    int fnContadorDlupex = Convert.ToInt32(collection["fnContadorDuplex"]);
                    var archivoContador = collection.Files[0];

                    //archivo pdf
                    var fileName = archivoContador.FileName;
                    string folderName = @"Sharp\Contador";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivoContador.CopyTo(stream);
                    }

                    sharpRepository.registrarAdminContadorXmes(id,
                        newname, 
                        archivoContador.FileName,
                        fdContador, 0, fnContadorMono,
                        fnContadorColor,
                        Convert.ToInt32(archivoContador.Length),
                        fdDocumentoCargado,
                        httpContextAccessor.HttpContext.User.Identity.Name, 
                        fnContadorDlupex);
                }
                return RedirectToAction("RegistroAdministracion", new { id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarResguardoReubicacion(IFormCollection collection)
        {
            try
            {
                int id = Convert.ToInt32(collection["item.pkInventarioReubicacion"]);
                int fkid = Convert.ToInt32(collection["item.fkInventarioSharp"]);
                if (collection.Files.Count > 0)
                {
                    var archivoResguardoReubicacion = collection.Files[0];

                    //archivo pdf
                    var fileName = archivoResguardoReubicacion.FileName;
                    string folderName = @"Sharp\Resguardo";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivoResguardoReubicacion.CopyTo(stream);
                    }

                    sharpRepository.InsertResguardoReubicacion(id, fileName, 
                                        httpContextAccessor.HttpContext.User.Identity.Name,
                                        newname);
                }
                return RedirectToAction("Detalle", new { id = fkid });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarReubicacion(IFormCollection collection)
        {
            try
            {
                int id = Convert.ToInt32(collection["item.pkInventarioReubicacion"]);
                int fkid = Convert.ToInt32(collection["item.fkInventarioSharp"]);
                if (collection.Files.Count > 0)
                {
                    var archivoResguardoReubicacion = collection.Files[0];

                    //archivo pdf
                    var fileName = archivoResguardoReubicacion.FileName;
                    string folderName = @"Sharp\Resguardo";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

                    if (!Directory.Exists(newPath))
                        Directory.CreateDirectory(newPath);

                    Guid guid = Guid.NewGuid();
                    string newname = guid.ToString();
                    string fullPath = Path.Combine(newPath, newname);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        archivoResguardoReubicacion.CopyTo(stream);
                    }

                    sharpRepository.InsertReubicacion(id, fileName,
                                         httpContextAccessor.HttpContext.User.Identity.Name,
                                         newname);
                }
                return RedirectToAction("Detalle", new { id = fkid });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistroPdf(IFormCollection collection)
        {
            try
            {
                int id = Convert.ToInt32(collection["pkImpresora"]);
                if (collection.Files.Count > 0 && 
                    //Convert.ToInt32(collection["fnContadorInicial"]) != 0 && 
                    collection["fdAltaEquipo"] != "")
                {
                    var archivos = collection.Files[0];
                    //string qrRead = DecodeFiles(archivos);
                    var fileName = archivos.FileName;
                    string folderName = @"Sharp\Resguardo";
                    string webRootPath = environment.WebRootPath;
                    string newPath = Path.Combine(webRootPath, folderName);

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

                    sharpRepository.ActualizarRegistroPDF(id,
                                                        collection["fcObservaciones"],
                                                        httpContextAccessor.HttpContext.User.Identity.Name,
                                                        guid.ToString(),
                                                        fileName, 
                                                        Convert.ToInt32(collection["fnContadorInicial"]), 
                                                        Convert.ToDateTime(collection["fdAltaEquipo"]));

                    //return RedirectToAction("Detalle", new { id = Convert.ToInt32(collection["id"]) });
                }
                return RedirectToAction("Detalle", new { id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("Sharp/Archivo/{guid}")]
        public ActionResult Archivo(string guid)
        {
            InventarioSHARP archivo = sharpRepository.BuscarGuid(guid);

            string folderName = @"Sharp\Resguardo";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, archivo.fcArchivoGuid);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", archivo.fcArchivoNombreOrig);
            }
            return NotFound();
        }

        [Route("Sharp/ArchivoResguardoReubicacion/{guid}/{tipo}")]
        public ActionResult ArchivoResguardoReubicacion(string guid, int tipo)
        {
            //tabla reubicaciones
            InventarioSHARPReubicacion archivo = sharpRepository.BuscarGuidResguardoReubicaciones(guid, tipo);

            string folderName = @"Sharp\Resguardo";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            string pathArchivo = Path.Combine(newPath, tipo == 1 ? archivo.fcArchivoGuidResguardo : archivo.fcArchivoGuidReubicacion);
            if (System.IO.File.Exists(pathArchivo))
            {
                Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                return File(stream, "application/pdf", tipo == 1 ? archivo.fcArchivoNombreOrigResguardo : archivo.fcArchivoNombreOrigReubicacion);
            }
            return NotFound();
        }


        [Route("Sharp/Contador/{guid}")]
        public ActionResult Contador(string guid)
        {
            string folderName = @"Sharp\Contador";
            string webRootPath = environment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            

            ContadorSHARP archivo = sharpRepository.BuscarContadorGuid(guid);
            if (archivo != null)
            {
                string pathArchivo = Path.Combine(newPath, archivo.fcGuid);
                if (System.IO.File.Exists(pathArchivo))
                {
                    Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                    return File(stream, "application/pdf", archivo.fcNombreOriginal);
                }
            }
            else//contador de administracion
            {
                ContadorAdministracion archivo1 = sharpRepository.BuscarContadorAdminGuid(guid);
                string pathArchivo = Path.Combine(newPath, archivo1.fcGuid);
                if (System.IO.File.Exists(pathArchivo))
                {
                    Stream stream = System.IO.File.Open(pathArchivo, FileMode.Open);
                    return File(stream, "application/pdf", archivo1.fcNombreOriginal);
                }
            }
            
            return NotFound();
        }

        // GET: Sharp/Edit/5
        public ActionResult Edit(int id)
        {
            //busqueda en inventario

            return View(sharpRepository.busquedaInvEdit(id));
        }

        // POST: Sharp/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                int pkImpresora = Convert.ToInt32(collection["pkImpresora"]);
                string fcOrgano = Convert.ToString(collection["fcOrgano"]);
                string fcInmueble = Convert.ToString(collection["fcInmueble"]);
                string fcUbicacionDetalle = Convert.ToString(collection["fcUbicacionDetalle"]);
                string fcEstado = Convert.ToString(collection["fcEstado"]);
                string fcCiudad = Convert.ToString(collection["fcCiudad"]);
                string fcDomicilio = Convert.ToString(collection["fcDomicilio"]);
                string fcIDInmueble = Convert.ToString(collection["fcIDInmueble"]);

                sharpRepository.updateInventarioSharp(pkImpresora, fcOrgano, fcInmueble,
                    fcUbicacionDetalle, fcEstado, fcCiudad.ToUpper(), fcDomicilio,fcIDInmueble);

                //return RedirectToAction(nameof(Index));
                return RedirectToAction("Detalle", new { id });
            }
            catch
            {
                return View();
            }
        }
    }
}