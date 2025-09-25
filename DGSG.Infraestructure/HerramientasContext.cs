using DGSG.Core.ViewModel;
using DGSG.Core.ViewModel.Graficas;
using DGSG.Core.ViewModel.ResguardoTelefonia;
using DGSG.Core.ViewModel.Usuario;
using Microsoft.EntityFrameworkCore;

namespace DGSG.Infraestructure
{
    public class HerramientasContext : DbContext
    {
        public HerramientasContext(DbContextOptions<HerramientasContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Resguardo> Resguardo { get; set; }
        public DbSet<Accesorio> Accesorio { get; set; }
        public DbSet<ArchivoTelefonia> Archivo { get; set; }
        public DbSet<UsuarioSistema> UsuarioSistema { get; set; }
        public DbSet<BusquedaResguardo> BusquedaResguardos { get; set; }
        public DbSet<ResguardoValidacion> ResguardoValidacion { get; set; }
        public DbSet<GraficaTotalDirector> GraficaTotalDirector { get; set; }
    }
}
