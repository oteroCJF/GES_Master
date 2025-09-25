using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Models.Pivot;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace DGSG.Web.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PivotController : ControllerBase
    {
        private readonly IPivotRepository pivotRepository;

        public PivotController(IPivotRepository pivotRepository)
        {
            this.pivotRepository = pivotRepository;
        }

        [HttpGet]
        [Route("Contratos")]
        public RespuestaPivot Contratos()
        {
            //facets
            RespuestaPivot respuesta = new RespuestaPivot();
            
            List<Contrato> contratos = pivotRepository.GetContrato();

            Contrato c1 = contratos[0];
            //facets
            foreach (var item in c1.GetType().GetProperties())
            {
                Facet facet = new Facet();
                switch (item.Name)
                {
                    case "pkContrato": //int
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                    case "fdFechaInicio"://fecha
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "DateTime",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                    case "fdFechaTermino"://fecha
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "DateTime",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                    case "fnMinimo"://numero
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                    case "fnMaximo"://numero
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                    case "fcEstatus"://numero
                        List<PivotOrder> pivotOrders = new List<PivotOrder>();
                        PivotOrder pivot = new PivotOrder()
                        {
                            Name = "Estatus",
                            Order = (from c in contratos
                                     where c.fcEstatus!=null
                                     group c by c.fcEstatus into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders= pivotOrders
                        };
                        break;
                    default://string
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true
                        };
                        break;
                }

                //var entitiesNombreJson = new object[] { facet.Nombre, facet.facetP };

                var expando = new ExpandoObject();                

                respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
            }
            //items
            foreach (Contrato cont in contratos)
            {
                Item item = new Item()
                {
                    Id = cont.pkContrato.ToString(),
                    Name = cont.fcConcepto,
                    Description = cont.fcCobertura,
                    Href = ""
                };
                foreach (var columna in cont.GetType().GetProperties())
                {
                    switch (columna.Name)
                    {
                        case "pkContrato": //int
                            List<int> pc = new List<int>();
                            pc.Add(cont.pkContrato);
                            item.Facets.TryAdd(columna.Name, pc);
                            break;
                        case "fdFechaInicio"://fecha
                            List<string> lfI = new List<string>();
                            lfI.Add(cont.fdFechaInicio.ToString());
                            item.Facets.TryAdd(columna.Name, lfI);
                            break;
                        case "fdFechaTermino"://fecha
                            List<string> lfT = new List<string>();
                            lfT.Add(cont.fdFechaTermino.ToString());
                            item.Facets.TryAdd(columna.Name, lfT);
                            break;
                        case "fnMinimo"://numero
                            List<decimal?> fm = new List<decimal?>();
                            fm.Add(cont.fnMinimo);
                            item.Facets.TryAdd(columna.Name, fm);
                            break;
                        case "fnMaximo"://numero
                            List<decimal?> fmax = new List<decimal?>();
                            fmax.Add(cont.fnMaximo);
                            item.Facets.TryAdd(columna.Name, fmax);
                            break;
                        case "fcNumContrato"://string
                            List<string> fnumC= new List<string>();
                            fnumC.Add(cont.fcNumContrato);
                            item.Facets.TryAdd(columna.Name, fnumC);
                            break;
                        case "fcEstatus"://string
                            List<string> fest = new List<string>();
                            fest.Add(cont.fcEstatus);
                            item.Facets.TryAdd(columna.Name, fest);
                            break;
                    
                        default://string
                            //List<string> aux = new List<string>();
                            //aux.Add(columna);
                            //item.Facets.TryAdd(columna.Name, aux);
                            break;
                    }
                }
                respuesta.Items.Add(item);
            }
            return respuesta;
        }

        [HttpGet]
        [Route("EmpleadosDireccionGen")]
        public RespuestaPivot EmpleadosDireccionGen()
        {
            RespuestaPivot respuesta = new RespuestaPivot();

            List<EmpleadoDireccionGeneralEF> empleados = pivotRepository.GetEmpleadoDireccion();

            EmpleadoDireccionGeneralEF generalEF = empleados[0];
            //facets
            foreach (var item in generalEF.GetType().GetProperties())
            {
                Facet facet = new Facet();
                List<PivotOrder> pivotOrders = new List<PivotOrder>();
                PivotOrder pivot = new PivotOrder();
                //int
                FacetInt facetInt = new FacetInt();
                List<PivotOrderInt> pivotOrderInt = new List<PivotOrderInt>();
                PivotOrderInt pivot1 = new PivotOrderInt();

                switch (item.Name)
                {
                    case "TipoSangre":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Estatus",
                            Order = (from c in empleados
                                     group c by c.TipoSangre into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = "Tipo de sangre";
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "DireccionAreaE":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Dirección área",
                            Order = (from c in empleados
                                     group c by c.DireccionAreaE into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = "Dirección área";
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Puesto":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Puesto",
                            Order = (from c in empleados
                                     group c by c.Puesto into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Expediente":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Expediente",
                            Order = (from c in empleados
                                     group c by c.Expediente into p
                                     select new string(p.Key.ToString())).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "NombreCompleto":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "NombreCompleto",
                            Order = (from c in empleados
                                     group c by c.NombreCompleto into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "RFC":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "RFC",
                            Order = (from c in empleados
                                     group c by c.RFC into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Extension":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Extension",
                            Order = (from c in empleados
                                     group c by c.Extension into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "TelefonoCelular":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Telefono celular",
                            Order = (from c in empleados
                                     group c by c.NombreCompleto into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Foto":
                        facet.Nombre = "Foto";
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = false,
                            IsWordWheelVisible = false,
                            IsMetaDataVisible = false
                        };
                        break;
                    case "Genero":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Genero",
                            Order = (from c in empleados
                                     group c by c.Genero into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Nombramiento":
                        pivotOrders = new List<PivotOrder>();
                        pivot = new PivotOrder()
                        {
                            Name = "Nombramiento",
                            Order = (from c in empleados
                                     group c by c.Nombramiento into p
                                     select new string(p.Key)).ToList()
                        };
                        pivotOrders.Add(pivot);
                        facet.Nombre = item.Name;
                        facet.facetP = new FacetPropiedades()
                        {
                            Type = "String",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrders
                        };
                        respuesta.facet.TryAdd(facet.Nombre, facet.facetP);
                        break;
                    case "Edad":                        
                        pivotOrderInt = new List<PivotOrderInt>();
                        pivot1 = new PivotOrderInt()
                        {
                            Name = "Edad",
                            Order = (from c in empleados
                                     group c by c.Edad into p
                                     select p.Key).ToList()
                        };
                        pivotOrderInt.Add(pivot1);
                        facetInt.Nombre = item.Name;
                        facetInt.facetP = new FacetPropiedadesInt()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrderInt
                        };
                        respuesta.facet.TryAdd(facetInt.Nombre, facetInt.facetP);
                        break;
                    case "FechaIngresoCJF":
                        pivotOrderInt = new List<PivotOrderInt>();
                        pivot1 = new PivotOrderInt()
                        {
                            Name = "FechaIngresoCJF",
                            Order = (from c in empleados
                                     group c by c.FechaIngresoCJF into p
                                     select p.Key).ToList()
                        };
                        pivotOrderInt.Add(pivot1);
                        facetInt.Nombre = item.Name;
                        facetInt.facetP = new FacetPropiedadesInt()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrderInt
                        };
                        respuesta.facet.TryAdd(facetInt.Nombre, facetInt.facetP);
                        break;
                    case "FechaIngresoDireccion":
                        pivotOrderInt = new List<PivotOrderInt>();
                        pivot1 = new PivotOrderInt()
                        {
                            Name = "FechaIngresoDireccion",
                            Order = (from c in empleados
                                     group c by c.FechaIngresoDireccion into p
                                     select p.Key).ToList()
                        };
                        pivotOrderInt.Add(pivot1);
                        facetInt.Nombre = item.Name;
                        facetInt.facetP = new FacetPropiedadesInt()
                        {
                            Type = "Number",
                            IsFilterVisible = true,
                            IsWordWheelVisible = true,
                            IsMetaDataVisible = true,
                            Orders = pivotOrderInt
                        };
                        respuesta.facet.TryAdd(facetInt.Nombre, facetInt.facetP);
                        break;
                    default:
                        break;
                }
                //var expando = new ExpandoObject();                
            }
            //items
            foreach (EmpleadoDireccionGeneralEF empleado in empleados)
            {
                Item item = new Item()
                {
                    Id = empleado.Expediente.ToString(),
                    Name = empleado.NombreCompleto,
                    Description = empleado.Nombramiento,
                    Href = ""
                };
                foreach (var columna in empleado.GetType().GetProperties())
                {
                    List<string> stringVal = new List<string>();
                    List<int> intVal = new List<int>();
                    List<DateTime> dateVal = new List<DateTime>();
                    switch (columna.Name)
                    {
                        case "TipoSangre":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.TipoSangre);
                            item.Facets.TryAdd("Tipo de sangre", stringVal);
                            break;
                        case "DireccionAreaE":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.DireccionAreaE);
                            item.Facets.TryAdd("Dirección área", stringVal);
                            break;
                        case "Puesto":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Puesto);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Expediente":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Expediente.ToString());
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "NombreCompleto":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.NombreCompleto);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "RFC":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.RFC);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Extension":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Extension);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "TelefonoCelular":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.TelefonoCelular);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Foto":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Foto);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Genero":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Genero);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Nombramiento":
                            stringVal = new List<string>();
                            stringVal.Add(empleado.Nombramiento);
                            item.Facets.TryAdd(columna.Name, stringVal);
                            break;
                        case "Edad":
                            intVal = new List<int>();
                            intVal.Add(empleado.Edad);
                            item.Facets.TryAdd(columna.Name, intVal);
                            break;
                        case "FechaIngresoCJF":
                            intVal = new List<int>();
                            intVal.Add(empleado.FechaIngresoCJF);
                            item.Facets.TryAdd(columna.Name, intVal);
                            break;
                        case "FechaIngresoDireccion":
                            intVal = new List<int>();
                            intVal.Add(empleado.FechaIngresoDireccion);
                            item.Facets.TryAdd(columna.Name, intVal);
                            break;
                        default:
                            break;
                    }
                }
                    respuesta.Items.Add(item);
            }
            return respuesta;
        }

        //// GET: api/Pivot
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET: api/Pivot/5
        //[HttpGet("{id}", Name = "Get")]
        //public string Get(int id)
        //{
        //    return "value";
        //}  

        // POST: api/Pivot
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        // PUT: api/Pivot/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // DELETE: api/ApiWithActions/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
