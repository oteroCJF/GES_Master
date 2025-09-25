using DGSG.Infraestructure.Model;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace DGSG.Infraestructure.ModelEF.Sharp
{
    public class InventarioSharpEditAdmin
    {
        public int pkImpresora { get; set; }
        [DisplayName("Marca")]
        public string Marca { get; set; }
        [DisplayName("Modelo")]
        public string Modelo { get; set; }
        [DisplayName("Serie")]
        public string Serie { get; set; }
        [DisplayName("ID Inmueble")]
        public string idInmueble { get; set; }
        [DisplayName("Organo")]
        public string Organo { get; set; }
        [DisplayName("Inmueble")]
        public string Inmueble { get; set; }
        [DisplayName("Domicilio")]
        public string Domicilio { get; set; }
        [DisplayName("Estado")]
        public string Estado { get; set; }
        [DisplayName("Ciudad")]
        public string Ciudad { get; set; }
        [DisplayName("Resguardo")]
        public string ArchivoGuid { get; set; }
        [DisplayName("Contador inicial")]
        public int? ContadorInicial { get; set; }
        [DisplayName("Observaciones")]
        public string Observaciones { get; set; }
        [DisplayName("Fecha registro resguardo")]
        public DateTime? RegistroResguardo { get; set; }
        [DisplayName("Usuario registro")]
        public string UsuarioRegistroResguardo { get; set; }
        public List<SelectListItem> ListaEstados { get; set; }
        public List<SelectListItem> ListaCiudades { get; set; }
        public List<SelectListItem> ListaMarcas { get; set; }
        public List<SelectListItem> ListaModelos { get; set; }
        public List<InventarioSHARPReubicacion> ListaReubicaciones { get; set; }
        public List<ContadorAdministracion> ListaContadorAdministracion { get; set; }
        public List<ContadorSHARP> ListaContadorSharp { get; set; }
    }
}
