using DGSG.Core.ViewModel.ResguardoTelefonia;
using System.Collections.Generic;

namespace DGSG.Core.Interfaces.Repositories
{
    public interface IResguardoRepository
    {
        IEnumerable<BusquedaResguardo> busqueda(string text);
        IEnumerable<BusquedaResguardo> GetAll();
        Resguardo GetResguardoId(int Id);
        int ActualizarFecha(int Id,bool mdm, string guid,bool cambiosim);
        int InsertArchivo(int id, string fileName, string contentType, int lenght, string guid);
        int InsertArchivoBaja(int id, string filename, string guid);
        ArchivoTelefonia BuscarGuid(string guid);
        ArchivoTelefonia BuscarGuidBaja(string guid);
        ResguardoValidacion resguardoValidacionGuid(string guid);
        ResguardoValidacion resguardoBajaValidacionGuid(string guid);
    }
}