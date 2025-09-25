using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class DatoInmueble
    {
        public int fiClave { get; set; }
        public string fcAreas { get; set; }
        public int fiAdministrativas { get; set; }
        public int fiAuxiliares { get; set; }
        public int fiCajonesEstacionamiento { get; set; }
        public string fcDireccion { get; set; }
        public int fiCircuito { get; set; }
        public int fiClaveCiudad { get; set; }
        public int fiClaveEstado { get; set; }
        public int fiClaveInmueble { get; set; }
        public string fcConmutador { get; set; }
        public int fiMetrosContruccion { get; set; }
        public string fcDireccionInmueble { get; set; }
        public string fcEstadoOperativo { get; set; }
        public string fcEstatus { get; set; }
        public int fiNiveles { get; set; }
        public string fcNombreArea { get; set; }
        public string fcNombreCiudad { get; set; }
        public string fcNombreCircuito { get; set; }
        public string fcNombreEstado { get; set; }
        public string fcNombreInmueble { get; set; }
        public int fiOrganosJurisdiccionales { get; set; }
        public string fcPropietario { get; set; }
        public int fiRed { get; set; }
        public string fcRegimen { get; set; }
        public double fnRentaInicial { get; set; }
        public decimal fnRentaActual { get; set; }
        public string fcSerializado { get; set; }
        public int fiSotanos { get; set; }
        public decimal fnTerreno { get; set; }
        public string fcTipoPropiedad { get; set; }
        public string fcTipoUso { get; set; }
        public string fcUbicacionInmueble { get; set; }
        public int fiSuperficieUtil { get; set; }
    }
}
