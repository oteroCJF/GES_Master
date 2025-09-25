using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGSG.Web.Controllers
{
    [Authorize(Policy = "policyAdministradorServ", AuthenticationSchemes = "Windows")]
    public class AdministradorServController : Controller
    {
        // GET: AdministradorServController
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TableroAdmin()
        {
            return View();
        }
        public ActionResult konica()
        {
            return View("konica");
        }
        public ActionResult Luz()
        {
            return View("Luz");
        }
        public ActionResult Sharp()
        {
            return View("Sharp");
        }
        public ActionResult ConsumosComedor()
        {
            return View("ConsumosComedor");
        }
        public ActionResult ConsumosComedorWS()
        {
            return View("ConsumosComedorWS");
        }
        public ActionResult TelefoniaCelular()
        {
            return View("TelefoniaCelular");
        }
        public ActionResult TableroAdminId(int id)
        {
            ViewBag.id = id;
            return View("TableroAdminId");
        }

        public ActionResult AguaTratada()
        {
            return View();
        }

        public ActionResult AguaPotable()
        {
            return View();
        }

        // GET: AdministradorServController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdministradorServController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdministradorServController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdministradorServController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AdministradorServController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdministradorServController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdministradorServController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
