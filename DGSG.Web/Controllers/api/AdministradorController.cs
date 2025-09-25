using DGSG.Core.Interfaces.Repositories;
using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models.api.Administrador;
using DGSG.Web.Models.Views.Administrador;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AdministradorController : ControllerBase
    {
        private readonly IAdministradorRepository administradorRepository;
        private readonly IPlantillaRepository plantillaRepository;

        public AdministradorController(IAdministradorRepository administradorRepository,IPlantillaRepository plantillaRepository)
        {
            this.administradorRepository = administradorRepository;
            this.plantillaRepository = plantillaRepository;
        }
        // GET: api/Administrador
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        [HttpGet]
        [Route("GetMarcas")]
        public IActionResult GetMarcas()
        {
            try
            {
                return Ok(administradorRepository.GetMarcas());
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetModelosPorMarca")]
        public IActionResult GetModelosPorMarca(int id)
        {
            try
            {
                return Ok(administradorRepository.GetModelosPorMarca(id));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPerfiles")]
        public IActionResult GetPerfiles()
        {
            try
            {
                return Ok(administradorRepository.GetPerfiles());
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [Route("GetInfoInmueble")]
        public IActionResult GetInfoInmueble(string clave)
        {
            try
            {
                return Ok(administradorRepository.GetInfoInmueble(clave));
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("AgregarInventario")]
        public IActionResult AgregarInventario([FromBody]AgregarInventarioViewModel inventario)
        {
            try
            {
                if (!administradorRepository.inventarioExiste(inventario.imei))
                {
                    InventarioTelefoniaCJF invTel = new InventarioTelefoniaCJF()
                    {
                        FkMarca = inventario.marca,
                        FkModelo = inventario.modelo,
                        Tipo = 1,
                        TipoNombre = "Celular",
                        IMEI = inventario.imei,
                        SIM = inventario.sim,
                        NumeroDeLinea = inventario.numero,
                        FechaInicioVigencia = DateTime.Now,
                        FechaFinVigencia = DateTime.Now.AddYears(50)
                    };
                    return Ok(administradorRepository.agregarInventario(invTel));
                }
                else
                    return BadRequest("Imei ya registrado: " + inventario.imei);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("ModificarInventario")]
        public IActionResult ModificarInventario([FromBody]ModificarInventarioViewModel inventario)
        {
            try
            {

                if(inventario.sim.Length==0)
                    return BadRequest("Escribir SIM");
                if (inventario.numero.Length == 0)
                    return BadRequest("Escribir numero de linea");

                InventarioTelefoniaCJF inv = new InventarioTelefoniaCJF()
                {
                    IMEI = inventario.imei,
                    FkModelo = inventario.modelo,
                    FkMarca = inventario.marca,
                    NumeroDeLinea = inventario.numero,
                    SIM = inventario.sim
                };

                return Ok(administradorRepository.modificarInventario(inv));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Obtener la informacion de la plantilla
        /// </summary>
        /// <param name="exp">numero de expediente</param>
        /// <returns>clase info empleado</returns>
        [HttpGet]
        [Route("EmpleadoPorExp")]        
        public IActionResult EmpleadoPorExp(string exp)
        {
            try
            {
                //var emp = plantillaRepository.EmpleadoPorNumExpediente(exp);
                return Ok(plantillaRepository.EmpleadoPorNumExpediente(exp));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("BusquedaPorImei")]
        public IActionResult BusquedaPorImei(string imei)
        {
            try
            {
                return Ok(administradorRepository.InventarioImeiInformacion(imei));
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost]
        [Route("AgregarResguardo")]
        public IActionResult AgregarResguardo([FromBody]AgregarResguardo resg)
        {
            try
            {
                //string res = administradorRepository.AgregarResguardo(resg.imei, resg.empleado, resg.inmueble, resg.perfilSeleccionado);
                return Ok(administradorRepository.AgregarResguardo(resg.imei,
                    resg.empleado,
                    resg.inmueble,
                    resg.perfilSeleccionado, resg.reporte,
                    resg.proyectoSeleccionado,
                    resg.fechaInicioPago,
                    resg.contactoAlt));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetMotivos")]
        public IActionResult GetMotivos()
        {
            try
            {
                return Ok(administradorRepository.ObtenerMotivosBajas());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("BajaResguardo")]
        public IActionResult BajaResguardo([FromBody]BajaResguardo resg)
        {
            try
            {
                return Ok(administradorRepository.BajaResguardo(resg.numResguardo, resg.selectMotivo, resg.numReporte));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetInfoBajaResguardo")]
        public IActionResult GetInfoBajaResguardo([FromQuery]int id)
        {
            try
            {
                return Ok(administradorRepository.infoBajaId(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetInfoCambioResguardo")]
        public IActionResult GetInfoCambioResguardo([FromQuery]int id)
        {
            try
            {
                return Ok(administradorRepository.infoCambioTelefonia(id));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("ActualizarResguardo")]
        public IActionResult ActualizarResguardo([FromBody]ActualizarResguardo resguardo)
        {
            try
            {
                if (resguardo == null) { return BadRequest(); }

                return Ok(administradorRepository.ActualizarResg(resguardo.cambioPerfil,
                    resguardo.selectPerfil,
                    resguardo.cambioEmpleado,
                    resguardo.cambioInmueble,
                    resguardo.resguardo,
                    resguardo.inmueble,
                    resguardo.empleado));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetProyectos")]
        public IActionResult GetProyectos()
        {
            try
            {
                return Ok(administradorRepository.GetProyectos());
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        // GET: api/Administrador/5
        //[HttpGet("{id}", Name = "Get")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST: api/Administrador
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT: api/Administrador/5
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