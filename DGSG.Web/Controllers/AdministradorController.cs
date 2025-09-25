using ClosedXML.Excel;
using DGSG.Infraestructure.RepositoriesEF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace DGSG.Web.Controllers
{
    [Authorize(Policy = "policyAdministrador",AuthenticationSchemes = "Windows")]
    public class AdministradorController : Controller
    {
        private readonly IAdministradorRepository repository;

        public AdministradorController(IAdministradorRepository repository)
        {
            this.repository = repository;
        }

        // GET: Administrador
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Inventario(int id)
        {
            using (var workbook = new XLWorkbook())
            {
                //var worksheet = workbook.Worksheets.Add("Users");
                //var currentRow = 1;
                //worksheet.Cell(currentRow, 1).Value = "Id";
                //worksheet.Cell(currentRow, 2).Value = "Username";

                //foreach (var user in users)
                //{
                //    currentRow++;
                //    worksheet.Cell(currentRow, 1).Value = user.Id;
                //    worksheet.Cell(currentRow, 2).Value = user.Username;
                //}
                
                workbook.AddWorksheet(repository.GetInventario(id));

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        string.Format("Inventario_{0}.xlsx", DateTime.Now.ToString("s")));
                }
            }
        }

        public ActionResult Verificar()
        {
            return View();
        }

        public ActionResult InventarioAgregar()
        {
            return View();
        }

        public ActionResult ResguardoAgregar()
        {
            return View();
        }

        public ActionResult ResguardoBaja()
        {
            return View();
        }

        public ActionResult ResguardoCambio()
        {
            return View();
        }

        public ActionResult InventarioCambio()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Verificar(IFormCollection collection)
        {
            try
            {
                string[] numId = collection["NumId"].ToString().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                string[] numExp = collection["NumExp"].ToString().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                string[] numImei = collection["NumIMEI"].ToString().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                string[] numCel = collection["NumCel"].ToString().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                var resultado = repository.GetResguardosTelefoniaCJF(numId, numExp, numImei, numCel);

                // TODO: Add insert logic here
                //ViewData["rBusqueda"] = resultado;

                ViewBag.consultaR = resultado.AsNoTracking();

                return View("Verificar");
                //return RedirectToAction(nameof(Verificar));
            }
            catch
            {
                return View(nameof(Verificar));
            }
        }

        // GET: Administrador/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Administrador/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Administrador/Create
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

        // GET: Administrador/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Administrador/Edit/5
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

        // GET: Administrador/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Administrador/Delete/5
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