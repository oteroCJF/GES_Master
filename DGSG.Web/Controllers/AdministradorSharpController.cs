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
    [Authorize(Policy = "policyAdministradorSharp", AuthenticationSchemes = "Windows")]
    public class AdministradorSharpController : Controller
    {
        private readonly ISharpRepository repository;
        private readonly IHostingEnvironment environment;

        public AdministradorSharpController(ISharpRepository repository, IHostingEnvironment environment)
        {
            this.repository = repository;
            this.environment = environment;
        }
        // GET: AdministradorSharpController
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Verificar()
        {
            return View();
        }

        public ActionResult Reubicar()
        {
            return View();
        }


        public ActionResult Reportes()
        {
            return View();
        }

        public ActionResult InventarioAgregarSharp()
        {
            //obtener marcas
            InventarioAgregarSharp inventario = new InventarioAgregarSharp();

            inventario.listMarcas = repository.GetMarcas();

            return View(inventario);
        }

        [HttpGet]
        public ActionResult InventarioEditSharpAdmin(int id)
        {
            return View(repository.EditAdminSharpId(id));
        }

        [Route("AdministradorSharp/QuitarContadorSharp/{id}")]
        public ActionResult QuitarContadorSharp(int id)
        {
            try
            {
                var contador = repository.buscarContadorSharp(id);
                //eliminar pdf
                string folderName = @"Sharp\Contador";
                string webRootPath = environment.WebRootPath;
                string newPath = Path.Combine(webRootPath, folderName);
                string pathArchivo = Path.Combine(newPath, contador.fcGuid);
                if (System.IO.File.Exists(pathArchivo))
                {
                    System.IO.File.Delete(pathArchivo);
                    //return File(stream, "application/pdf", archivoTelefonia.NombreOriginal);
                    //eliminar registro de la base de datos
                    repository.quitarContadorSharp(id);
                }
                return RedirectToAction("InventarioEditSharpAdmin", new { id = contador.fkImpresora });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Route("AdministradorSharp/QuitarContadorAdministracion/{id}")]
        public ActionResult QuitarContadorAdministracion(int id)
        {
            try
            {
                var contador = repository.buscarContadorAdministracion(id);
                //eliminar pdf
                string folderName = @"Sharp\Contador";
                string webRootPath = environment.WebRootPath;
                string newPath = Path.Combine(webRootPath, folderName);
                string pathArchivo = Path.Combine(newPath, contador.fcGuid);
                if (System.IO.File.Exists(pathArchivo))
                {
                    System.IO.File.Delete(pathArchivo);
                    //eliminar registro de la base de datos
                    repository.quitarContadorAdministracion(id);
                }
                return RedirectToAction("InventarioEditSharpAdmin", new { id = contador.fkImpresora });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Route("AdministradorSharp/QuitarResguardo/{id}")]
        public ActionResult QuitarResguardo(int id)
        {
            try
            {
                var contador = repository.buscarResguardo(id);
                //eliminar pdf
                string folderName = @"Sharp\Resguardo";
                string webRootPath = environment.WebRootPath;
                string newPath = Path.Combine(webRootPath, folderName);
                string pathArchivo = Path.Combine(newPath, contador.fcArchivoGuid);
                if (System.IO.File.Exists(pathArchivo))
                {
                    System.IO.File.Delete(pathArchivo);
                    //actualizar registro de la base de datos
                    repository.actualizarInventarioSharpResguardo(id);
                }
                return RedirectToAction("InventarioEditSharpAdmin", new { id = contador.pkImpresora });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Route("AdministradorSharp/QuitarReubicacionR/{id}")]
        public ActionResult QuitarReubicacionR(int id)
        {
            try
            {
                var inventarioR = repository.BuscarInventarioSharpReubicacion(id);
                //eliminar pdf - reubicación resguardo
                string folderName = @"Sharp\Resguardo";
                string webRootPath = environment.WebRootPath;
                string newPath = Path.Combine(webRootPath, folderName);
                string pathArchivo = Path.Combine(newPath, inventarioR.fcArchivoGuidResguardo);
                if (System.IO.File.Exists(pathArchivo))
                {
                    System.IO.File.Delete(pathArchivo);
                    //actualizar registro de la base de datos
                    repository.actualizarInventarioReubicacionSharpResguardo(id);
                }
                return RedirectToAction("InventarioEditSharpAdmin", new { id = inventarioR.fkInventarioSharp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Route("AdministradorSharp/QuitarReubicacionResgReub/{id}")]
        public ActionResult QuitarReubicacionResgReub(int id)
        {
            try
            {
                var inventarioR = repository.BuscarInventarioSharpReubicacion(id);
                //eliminar pdf - reubicación resguardo
                string folderName = @"Sharp\Resguardo";
                string webRootPath = environment.WebRootPath;
                string newPath = Path.Combine(webRootPath, folderName);
                string pathArchivo = Path.Combine(newPath, inventarioR.fcArchivoGuidReubicacion);
                if (System.IO.File.Exists(pathArchivo))
                {
                    System.IO.File.Delete(pathArchivo);
                    //actualizar registro de la base de datos
                    repository.actualizarInventarioReubicacionSharpReub(id);
                }
                return RedirectToAction("InventarioEditSharpAdmin", new { id = inventarioR.fkInventarioSharp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        
        [Route("AdministradorSharp/BajaInventario/")]
        public ActionResult BajaInventario([FromBody]BajaInventarioPost bajaInventario)
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("AdministradorSharp/GetReporte")]
        public ActionResult GetReporte() 
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
