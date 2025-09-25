using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Spire.Doc;
using Spire.Doc.Fields;
using System.Drawing;
using System.IO;

namespace DGSG.Web.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly IInmuebleRepository repository;
        private readonly IHostingEnvironment environment;

        public InmueblesController(IInmuebleRepository repository, IHostingEnvironment environment)
        {
            this.repository = repository;
            this.environment = environment;
        }
        // GET: Inmuebles
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Generarpdf(int id)
        {
            Inmueble inmueble = repository.GetInfoInmueble(id);

            Document document = new Document();
            var path = Path.Combine(environment.WebRootPath, @"Ficha\Ficha.docx");
            document.LoadFromFile(path);

            document.Replace("||1||", inmueble.fcTitular, false, true);//titular
            document.Replace("||2||", inmueble.fcPuesto, false, true);//puesto
            document.Replace("||3||", inmueble.fcNombre, false, true);//nombre titular
            document.Replace("||4||", inmueble.fcDireccion, false, true);//dirección
            document.Replace("||5||", inmueble.fcCelular, false, true);//celular
            document.Replace("||6||", inmueble.fcExtension, false, true);//extension
            document.Replace("||7||", inmueble.fcDireccion, false, true);//dirección
            document.Replace("||8||", inmueble.fcRegimen, false, true);//regimen
            document.Replace("||9||", inmueble.fcConmutador, false, true);//numero de conmutador
            document.Replace("||10||", inmueble.fnMetros2Terreno.ToString("N"), false, true);//metros cuadros terreno
            document.Replace("||11||", inmueble.fnMetros2Construccion.ToString("N"), false, true);//metros cuadrados construccion
            document.Replace("||12||", inmueble.fiNiveles.ToString(), false, true);//niveles - pisos
            document.Replace("||13||", inmueble.fnMontoAsegurado.ToString("C"), false, true);
            document.Replace("||14||", inmueble.fnPresupuestoAnual.ToString("C"), false, true);
            document.Replace("||15||", inmueble.fiUnidadesAdministrativas.ToString(), false, true);
            document.Replace("||16||", inmueble.fiOrganosJurisdiccionales.ToString(), false, true);
            document.Replace("||17||", inmueble.fiServidoresPublicos.ToString(), false, true);
            document.Replace("||18||", inmueble.fcRelacionClientes, false, true);

            //imagenes
            Bitmap imgInmuebles = new Bitmap(Image.FromFile(Path.Combine(environment.WebRootPath, @"img\inmuebles\" + inmueble.fcClave + ".jpg")));
            Bitmap imgUbicacion = new Bitmap(Image.FromFile(Path.Combine(environment.WebRootPath, @"img\ubicacion\" + inmueble.fcClave + ".jpg")));

            Table table1 = (Table)document.Sections[0].Tables[1];
            Table tableFoto = (Table)document.Sections[0].Tables[0];

            DocPicture pictureInmueble = table1.Rows[2].Cells[0].Paragraphs[0].AppendPicture(imgInmuebles);
            DocPicture pictureUbicacion = table1.Rows[2].Cells[1].Paragraphs[0].AppendPicture(imgUbicacion);

            pictureInmueble.LayoutInCell = true;
            pictureInmueble.Width = 260;
            pictureInmueble.Height = 170;

            pictureUbicacion.LayoutInCell = true;
            pictureUbicacion.Width = 260;
            pictureUbicacion.Height = 170;

            Bitmap imgFoto = new Bitmap(Image.FromFile(Path.Combine(environment.WebRootPath, @"img\titulares\"+inmueble.fcExpediente+".jpg")));
            DocPicture pictureFoto = tableFoto.Rows[0].Cells[0].Paragraphs[0].AppendPicture(imgFoto);

            pictureFoto.LayoutInCell = true;
            pictureFoto.Width = 70;
            pictureFoto.Height = 85;

            //tableFoto.AutoFit(AutoFitBehaviorType.AutoFitToWindow);

            byte[] toArray = null;
            using (MemoryStream ms1 = new MemoryStream())
            {
                document.SaveToStream(ms1, FileFormat.PDF);
                toArray = ms1.ToArray();
            }


            return File(toArray, "application/pdf", inmueble.fcNombre + ".pdf");
        }

        //// GET: Inmuebles/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: Inmuebles/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: Inmuebles/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(IFormCollection collection)
        //{
        //    try
        //    {
        //        // TODO: Add insert logic here

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: Inmuebles/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: Inmuebles/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        // TODO: Add update logic here

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: Inmuebles/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: Inmuebles/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        // TODO: Add delete logic here

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}