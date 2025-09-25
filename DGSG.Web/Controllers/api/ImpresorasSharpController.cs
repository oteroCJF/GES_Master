using DGSG.Infraestructure.ModelEF.Sharp;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using System;
using System.Threading.Tasks;

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ImpresorasSharpController : ControllerBase
    {

        private readonly ISharpRepository sharpRepository;
        private readonly IHttpContextAccessor httpContextAccessor;

        public ImpresorasSharpController(ISharpRepository sharpRepository, IHttpContextAccessor httpContextAccessor)
        {
            this.sharpRepository = sharpRepository;
            this.httpContextAccessor = httpContextAccessor;
        }

        [HttpGet("busque/{serie}")]
        public ActionResult Busque(string serie)
        {
            try
            {
                var aa = sharpRepository.Busqueda(serie);
                return Ok(aa);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet]
        [Route("infoInmuebleID")]
        public ActionResult infoInmuebleID(int id)
        {
            try
            {
                return Ok(sharpRepository.getInfoInmueble(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("getModelo")]
        public ActionResult getModelo(int id)
        {
            try
            {
                return Ok(sharpRepository.GetModelo(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("infoInmuebleSharpID")]
        public ActionResult infoInmuebleSharpID(int id)
        {
            try
            {
                return Ok(sharpRepository.getInfoInmuebleSharp(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ReubicarSharp")]
        public ActionResult ReubicarSharp([FromBody] InventarioSharpReubicarPost reubicarPost)
        {
            try
            {
                return Ok(sharpRepository.ReubicacionInventarioSharp(reubicarPost,
                    httpContextAccessor.HttpContext.User.Identity.Name));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("InventarioAgregarSharp")]
        public ActionResult InventarioAgregarSharp([FromBody] InventarioAgregarSharp collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (!sharpRepository.ExisteSerie(collection.fcSerieImpresora))
                    {
                        return Ok(sharpRepository.agregarInventarioSharp(collection, httpContextAccessor.HttpContext.User.Identity.Name));
                    }
                    else
                    {
                        return BadRequest(new StringValues("Serie registrada"));
                    }
                }
                return BadRequest(ModelState.Values);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListaSharp")]
        public async Task<IActionResult> ListaSharp(string searchString, int? pageNumber)
        {
            try
            {
                var resultado = sharpRepository.ListaImpresoras(searchString);
                //var aa = PaginatedList<object>.CreateAsync(resultado.AsNoTracking(), pageNumber ?? 1, 30);
                var x = PaginatedList<object>.CreateAsync(resultado.AsNoTracking(), pageNumber ?? 1, 30);
                PaginatedList<object> paginatedList = await x;
                return Ok(paginatedList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("BusquedaSerieReubicacion")]
        public ActionResult BusquedaSerieReubicacion(string serie)
        {
            try
            {
                return Ok(sharpRepository.BusquedaSerieImpresora(serie));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //// GET: api/ImpresorasSharp
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET: api/ImpresorasSharp/5
        //[HttpGet("{id}", Name = "Get")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST: api/ImpresorasSharp
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT: api/ImpresorasSharp/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE: api/ApiWithActions/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
