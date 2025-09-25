using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DGSG.Core.ViewModel.Plantilla;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IAdministradorRepository
    {
        ICollection<InventarioTelefoniaEF> GetInventarioTelefonia(int id);
        IQueryable<ResguardoTelefoniaEF> GetResguardosTelefoniaCJF(string[] numId,string[] numExpB, string[] emeiB, string[] numeroF);
        IQueryable<MarcaEF> GetMarcas();
        IQueryable<ModeloEF> GetModelosPorMarca(int id);
        IQueryable<PerfilEF> GetPerfiles();
        InmuebleEF GetInfoInmueble(string clave);
        IQueryable<ImeiFilterEF> FilterImei(string imei);
        bool inventarioExiste(string imei);
        int agregarInventario(InventarioTelefoniaCJF inventario);
        bool EmpleadoConResguardoActivo(string numExpediente);
        bool IMEIconResguardoActivo(string IMEI);
        bool ExisteIMEI(string IMEI);
        InventarioTelefoniaEF InventarioImeiInformacion(string imei);
        string AgregarResguardo(InventarioTelefoniaEF inv, EmpleadoPlantilla empleado, InmuebleEF inmueble, int perfil, string reporte, int proyecto, DateTime fechaInicioPago, string contactoAlt);        
        IQueryable<CTMotivoBaja> ObtenerMotivosBajas();
        ResguardoInfoBajaTelefoniaEF infoBajaId(int id);
        bool BajaResguardo(int id, int motivo,string reporte);
        ResguardoInfoCambioTelefoniaEF infoCambioTelefonia(int id);
        string ActualizarResg(bool cambioPerfil, int? selectPerfil, bool cambioEmpleado, bool cambioInmueble, ResguardoInfoCambioTelefoniaEF rCambio, InmuebleEF inmueble, EmpleadoPlantilla empleado);
        ResguardoTelefoniaEF GetResguardoTelefoniaCJF(int id);
        int modificarInventario(InventarioTelefoniaCJF inventario);
        IQueryable<Proyecto> GetProyectos();
        DataTable GetInventario(int id);
    }
}