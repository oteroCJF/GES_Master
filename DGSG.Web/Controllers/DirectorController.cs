using DGSG.Infraestructure.ModelEF;
using DGSG.Infraestructure.RepositoriesEF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGSG.Web.Controllers
{
    [Authorize(Policy = "policyDirector", AuthenticationSchemes = "Windows")]
    public class DirectorController : Controller
    {
        private readonly IDirectorRepository directorRepository;
        private readonly IAdministradorRepository administradorRepository;

        public DirectorController(IDirectorRepository directorRepository,
                                  IAdministradorRepository administradorRepository)
        {
            this.directorRepository = directorRepository;
            this.administradorRepository = administradorRepository;
        }
        // GET: Director
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Inventario()
        {
            return View();
        }

        public ActionResult Facturas()
        {
            return View();
        }

        public ActionResult Detalle(int id)
        {
            if (directorRepository.DirectorResguardoPertenece(Utilerias.UsuarioDominio(User.Identity.Name), id))
            {
                ResguardoTelefoniaEF resguardo = administradorRepository.GetResguardoTelefoniaCJF(id);
                resguardo.Inventario = administradorRepository.GetInventarioTelefonia(id);

                ViewBag.consultaR = resguardo;

                return View();
            }
            else
                return View("Error");
        }

        public ActionResult RegistroSAIDC()
        {
            return View();
        }

        public ActionResult Error()
        {
            return View();
        }

        // POST: Director/Create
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

        // GET: Director/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Director/Edit/5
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

        // GET: Director/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Director/Delete/5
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
    }
}