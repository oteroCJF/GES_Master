using DGSG.Infraestructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class InmuebleController : ControllerBase
    {
        private readonly IInmuebleRepository repository;

        public InmuebleController(IInmuebleRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        [Route("GetInfoInmueblePorEstado")]
        public IActionResult GetInfoInmueblePorEstado([FromQuery]int Circuito)
        {
            try
            {
                return Ok(repository.GetInmuebleInfoEstado(Circuito));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPoints")]
        public IActionResult GetPoints()
        {
            try
            {
                return Ok(repository.getPoints());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetInfoInmueble")]
        public IActionResult GetInfoInmueble([FromQuery]int id)
        {
            try
            {
                return Ok(repository.GetInfoInmueble(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Inmueble
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT: api/Inmueble/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
