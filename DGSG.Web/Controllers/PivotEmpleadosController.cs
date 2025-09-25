using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGSG.Web.Controllers
{
    public class PivotEmpleadosController : Controller
    {
        // GET: PivotEmpleados
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List()
        {
            //lista de empleados
            return View();
        }

        // GET: PivotEmpleados/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PivotEmpleados/Create
        public ActionResult Agregar()
        {
            return View();
        }

        // POST: PivotEmpleados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Agregar(IFormCollection collection)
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

        // GET: PivotEmpleados/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PivotEmpleados/Edit/5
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

        // GET: PivotEmpleados/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PivotEmpleados/Delete/5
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