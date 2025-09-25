using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DGSG.Infraestructure.Model
{
    public partial class BD_HerramientasDGSGContext : DbContext
    {
        public BD_HerramientasDGSGContext()
        {
        }

        public BD_HerramientasDGSGContext(DbContextOptions<BD_HerramientasDGSGContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AreaInmueble> AreaInmueble { get; set; }
        public virtual DbSet<CierreKonikaInmueble> CierreKonikaInmueble { get; set; }
        public virtual DbSet<ConsumoComedor> ConsumoComedor { get; set; }
        public virtual DbSet<ContadorAdministracion> ContadorAdministracion { get; set; }
        public virtual DbSet<ContadorSHARP> ContadorSHARP { get; set; }
        public virtual DbSet<Contrato> Contrato { get; set; }
        public virtual DbSet<ContratoCJF> ContratoCJF { get; set; }
        public virtual DbSet<CTEscolaridad> CTEscolaridad { get; set; }
        public virtual DbSet<CTEstadoRep> CTEstadoRep { get; set; }
        public virtual DbSet<CTMotivoBaja> CTMotivoBaja { get; set; }
        public virtual DbSet<CTPosgrado> CTPosgrado { get; set; }
        public virtual DbSet<DatoInmueble> DatoInmueble { get; set; }
        public virtual DbSet<ddMunicipio> ddMunicipio { get; set; }
        public virtual DbSet<DireccionArea> DireccionArea { get; set; }
        public virtual DbSet<EmpleadoAdmin> EmpleadoAdmin { get; set; }
        public virtual DbSet<EmpleadoAdminServ> EmpleadoAdminServ { get; set; }
        public virtual DbSet<EmpleadoAdminSharp> EmpleadoAdminSharp { get; set; }
        public virtual DbSet<EmpleadoCJF> EmpleadoCJF { get; set; }
        public virtual DbSet<EmpleadoDireccionGeneral> EmpleadoDireccionGeneral { get; set; }
        public virtual DbSet<EmpleadoDireccionGeneralJefe> EmpleadoDireccionGeneralJefe { get; set; }
        public virtual DbSet<EmpleadoDirector> EmpleadoDirector { get; set; }
        public virtual DbSet<Inmueble> Inmueble { get; set; }
        public virtual DbSet<InmuebleEmpleadoResponsableCJF> InmuebleEmpleadoResponsableCJF { get; set; }
        public virtual DbSet<InmuebleIDTEL> InmuebleIDTEL { get; set; }
        public virtual DbSet<InmueblesCJF> InmueblesCJF { get; set; }
        public virtual DbSet<InventarioSHARP> InventarioSHARP { get; set; }
        public virtual DbSet<InventarioSHARPReubicacion> InventarioSHARPReubicacion { get; set; }
        public virtual DbSet<InventarioTelefoniaCJF> InventarioTelefoniaCJF { get; set; }
        public virtual DbSet<MarcaCJF> MarcaCJF { get; set; }
        public virtual DbSet<ModeloCJF> ModeloCJF { get; set; }
        public virtual DbSet<PagoAguaPotable> PagoAguaPotable { get; set; }
        public virtual DbSet<PagoAguasTratadas> PagoAguasTratadas { get; set; }
        public virtual DbSet<PagoLuz> PagoLuz { get; set; }
        public virtual DbSet<PerfilCJF> PerfilCJF { get; set; }
        public virtual DbSet<Proyecto> Proyecto { get; set; }
        public virtual DbSet<PuestoCJF> PuestoCJF { get; set; }
        public virtual DbSet<ResgInvTelefoniaCJF> ResgInvTelefoniaCJF { get; set; }
        public virtual DbSet<ResguardoTelefoniaArchivosCJF> ResguardoTelefoniaArchivosCJF { get; set; }
        public virtual DbSet<ResguardoTelefoniaBaja> ResguardoTelefoniaBaja { get; set; }
        public virtual DbSet<ResguardoTelefoniaBajaArch> ResguardoTelefoniaBajaArch { get; set; }
        public virtual DbSet<ResguardoTelefoniaCJF> ResguardoTelefoniaCJF { get; set; }
        public virtual DbSet<RetiroImpKonika> RetiroImpKonika { get; set; }
        public virtual DbSet<RetiroImpKonikaDocBajaOp> RetiroImpKonikaDocBajaOp { get; set; }
        public virtual DbSet<SalidaImpKonica> SalidaImpKonica { get; set; }
        public virtual DbSet<ServicioInmueble> ServicioInmueble { get; set; }
        public virtual DbSet<TipoSangre> TipoSangre { get; set; }
        public virtual DbSet<UnidadCJF> UnidadCJF { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("name=DatabaseConnection");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AreaInmueble>(entity =>
            {
                entity.HasKey(e => e.pkClave);
            });

            modelBuilder.Entity<CierreKonikaInmueble>(entity =>
            {
                entity.HasKey(e => e.pkCierreKonikaInmueble);

                entity.Property(e => e.fcCiudad)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcGuid)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginal)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuario)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdRegistro).HasColumnType("datetime");
            });

            modelBuilder.Entity<ConsumoComedor>(entity =>
            {
                entity.HasKey(e => e.pkConsumo);

                entity.Property(e => e.fcAdministracion)
                    .IsRequired()
                    .HasMaxLength(35)
                    .IsUnicode(false);

                entity.Property(e => e.fcComedor)
                    .IsRequired()
                    .HasMaxLength(35)
                    .IsUnicode(false);

                entity.Property(e => e.fcMes)
                    .IsRequired()
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.fcServicio)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.fdFechaConsumo).HasColumnType("datetime");
            });

            modelBuilder.Entity<ContadorAdministracion>(entity =>
            {
                entity.HasKey(e => e.pkContadorAdmin);

                entity.Property(e => e.fcGuid)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginal)
                    .IsRequired()
                    .HasMaxLength(400)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioRegistro)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdContador).HasColumnType("datetime");

                entity.Property(e => e.fdDocumentoCargado).HasColumnType("datetime");

                entity.Property(e => e.fdRegistro).HasColumnType("datetime");
            });

            modelBuilder.Entity<ContadorSHARP>(entity =>
            {
                entity.HasKey(e => e.pkContadores);

                entity.Property(e => e.fcGuid)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginal)
                    .IsRequired()
                    .HasMaxLength(400)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioRegistro)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdContador).HasColumnType("datetime");

                entity.Property(e => e.fdDocumentoCargado).HasColumnType("datetime");

                entity.Property(e => e.fdRegistro).HasColumnType("datetime");
            });

            modelBuilder.Entity<Contrato>(entity =>
            {
                entity.HasKey(e => e.pkContrato);

                entity.Property(e => e.fcCobertura)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.fcConcepto)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcInstrumento)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcNumContrato)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcPrestadorServicio)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcProcedimientoAdjudicacion)
                    .HasMaxLength(80)
                    .IsUnicode(false);

                entity.Property(e => e.fdFechaInicio).HasColumnType("datetime");

                entity.Property(e => e.fdFechaTermino).HasColumnType("datetime");
            });

            modelBuilder.Entity<ContratoCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CTEscolaridad>(entity =>
            {
                entity.HasKey(e => e.pkCTEscolaridad);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CTEstadoRep>(entity =>
            {
                entity.HasKey(e => e.pkCTEstadoRep);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(80)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreInterno)
                    .IsRequired()
                    .HasMaxLength(80)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CTMotivoBaja>(entity =>
            {
                entity.HasKey(e => e.pkMotivo);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CTPosgrado>(entity =>
            {
                entity.HasKey(e => e.pkCTPosgrado);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DatoInmueble>(entity =>
            {
                entity.HasKey(e => e.fiClave);
            });

            modelBuilder.Entity<ddMunicipio>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FechaFin).HasColumnType("datetime");

                entity.Property(e => e.FechaInicio).HasColumnType("datetime");

                entity.Property(e => e.Usuario)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DireccionArea>(entity =>
            {
                entity.HasKey(e => e.pkDireccionArea);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(80)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreSigla)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.fdFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.fdInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmpleadoAdmin>(entity =>
            {
                entity.Property(e => e.Dominio)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmpleadoAdminServ>(entity =>
            {
                entity.HasKey(e => e.pkEmpleadoAdminServ);

                entity.Property(e => e.fcDominio)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fdRegistro).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmpleadoAdminSharp>(entity =>
            {
                entity.HasKey(e => e.pkEmpleadoAdminSharp);

                entity.Property(e => e.fcDominio)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fdRegistro).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmpleadoCJF>(entity =>
            {
                entity.Property(e => e.Adscripcion)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.NombramientoFin).HasColumnType("datetime");

                entity.Property(e => e.NombramientoInicio).HasColumnType("datetime");

                entity.Property(e => e.NombreCompleto)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroExpendiente)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroPlaza)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EmpleadoDireccionGeneral>(entity =>
            {
                entity.HasKey(e => e.pkEmpleadoDireccionGen);

                entity.Property(e => e.fcDominioCambio)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fcExtension)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fcFoto)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcMaterno)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombramiento)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcPaterno)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcRFC)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.fcTelefonoCelular)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fdCambio).HasColumnType("datetime");

                entity.Property(e => e.fdFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.fdIngresoCJF).HasColumnType("datetime");

                entity.Property(e => e.fdIngresoDireccionArea).HasColumnType("datetime");

                entity.Property(e => e.fdInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmpleadoDireccionGeneralJefe>(entity =>
            {
                entity.HasKey(e => e.pkEmpleadoDireccionGeneralJefe);
            });

            modelBuilder.Entity<EmpleadoDirector>(entity =>
            {
                entity.Property(e => e.Dominio)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<Inmueble>(entity =>
            {
                entity.HasKey(e => e.pkInmueble);

                entity.Property(e => e.fcCelular)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcClave)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.fcConmutador)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fcDireccion)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstatusInmueble)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcExpediente)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.fcExtension)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcLocalidad)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreArrendatario)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcPuesto)
                    .IsRequired()
                    .HasMaxLength(60)
                    .IsUnicode(false);

                entity.Property(e => e.fcRegimen)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcRelacionClientes)
                    .IsRequired()
                    .HasMaxLength(35)
                    .IsUnicode(false);

                entity.Property(e => e.fcTipoElevador)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcTipoMobiliario)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcTitular)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcUbicacionFisica)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsoInmueble)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fdLatitud).HasColumnType("decimal(18, 6)");

                entity.Property(e => e.fdLongitud).HasColumnType("decimal(18, 6)");

                entity.Property(e => e.fnMontoAutorizadoAlimentos).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.fnMontoDisponibleAlimentos).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.fnMontoPAE).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.fnMontoPagadoAlimentos).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.fnTotalDisponible).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.fnTotalPagado).HasColumnType("decimal(18, 4)");
            });

            modelBuilder.Entity<InmuebleEmpleadoResponsableCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<InmuebleIDTEL>(entity =>
            {
                entity.HasKey(e => e.pkInmuebleIDTEL);

                entity.Property(e => e.fcDomicilio)
                    .IsRequired()
                    .HasMaxLength(600)
                    .IsUnicode(false);

                entity.Property(e => e.fcEdificio)
                    .IsRequired()
                    .HasMaxLength(400)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<InmueblesCJF>(entity =>
            {
                entity.Property(e => e.Clave)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Direccion)
                    .IsRequired()
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(400)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<InventarioSHARP>(entity =>
            {
                entity.HasKey(e => e.pkImpresora);

                entity.Property(e => e.dtFechaAsignacion).HasColumnType("datetime");

                entity.Property(e => e.fcArchivoGuid)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcArchivoNombreOrig)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcCargoCJF)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcCiudad)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcContactoCJF)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcContactoEmailCJF)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDescrpcionAccesorio1)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDescrpcionAccesorio2)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDescrpcionAccesorio3)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDescrpcionAccesorio4)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDetalle)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcDomicilio)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstado)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcExpedienteCJF)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcFolio)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcIDInmueble)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcIPAddress)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcInmueble)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcMcanufacturer)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcModeloAccesorio1)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcModeloAccesorio2)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcModeloAccesorio3)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcModeloAccesorio4)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcModeloImpresora)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcObservaciones)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.fcOrgano)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcReporte)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcResguardanteCJF)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerieAccesorio1)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerieAccesorio2)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerieAccesorio3)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerieAccesorio4)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerieImpresora)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcStatus)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcTelefono)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcUbicacionDetalle)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioBaja)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioRegistroInventario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioRegistroResguardo)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdAltaEquipo).HasColumnType("datetime");

                entity.Property(e => e.fdBaja).HasColumnType("datetime");

                entity.Property(e => e.fdRegistroInventario).HasColumnType("datetime");

                entity.Property(e => e.fdRegistroResguardo).HasColumnType("datetime");
            });

            modelBuilder.Entity<InventarioSHARPReubicacion>(entity =>
            {
                entity.HasKey(e => e.pkInventarioReubicacion);

                entity.Property(e => e.fcArchivoGuidResguardo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcArchivoGuidReubicacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcArchivoNombreOrigResguardo)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcArchivoNombreOrigReubicacion)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcCiudad)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstado)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcIDInmueble)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcOrgano)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.fcReporte)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcResguardoUsuario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcReubicacionUsuario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioRegistroGuardado)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdRegistroGuardado).HasColumnType("datetime");

                entity.Property(e => e.fdResguardo).HasColumnType("datetime");

                entity.Property(e => e.fdReubicacion).HasColumnType("datetime");
            });

            modelBuilder.Entity<InventarioTelefoniaCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.IMEI)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroDeLinea)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SIM)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.TipoNombre)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MarcaCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ModeloCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<PagoAguaPotable>(entity =>
            {
                entity.HasKey(e => e.pkClave);

                entity.Property(e => e.pkClave).ValueGeneratedNever();

                entity.Property(e => e.fcInmueble)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcObservaciones)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcPeriodo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<PagoAguasTratadas>(entity =>
            {
                entity.HasKey(e => e.pkClave);

                entity.Property(e => e.pkClave).ValueGeneratedNever();

                entity.Property(e => e.fcInmueble)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcMonto)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fdFecha).HasColumnType("datetime");
            });

            modelBuilder.Entity<PagoLuz>(entity =>
            {
                entity.HasKey(e => e.pkClave);

                entity.Property(e => e.pkClave).ValueGeneratedNever();

                entity.Property(e => e.fcAnio)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcDireccion)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcMes)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcObservaciones)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.fcPoblado)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.fdFechaAlta).HasColumnType("datetime");

                entity.Property(e => e.fdFechaAtencionCFE).HasColumnType("datetime");

                entity.Property(e => e.fdFechaBaja).HasColumnType("datetime");
            });

            modelBuilder.Entity<PerfilCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Proyecto>(entity =>
            {
                entity.HasKey(e => e.pkProyecto);

                entity.Property(e => e.fcProyecto)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<PuestoCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Puesto)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ResgInvTelefoniaCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<ResguardoTelefoniaArchivosCJF>(entity =>
            {
                entity.Property(e => e.FechaCarga).HasColumnType("datetime");

                entity.Property(e => e.Guid)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.NombreOriginal)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.contentType)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ResguardoTelefoniaBaja>(entity =>
            {
                entity.HasKey(e => e.pkResguardoTelefoniaBaja);

                entity.Property(e => e.fcGuidValidacion)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcReporte)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fdResguardo).HasColumnType("datetime");
            });

            modelBuilder.Entity<ResguardoTelefoniaBajaArch>(entity =>
            {
                entity.HasKey(e => e.pkResgTelBajaArch);

                entity.Property(e => e.fcGuidValidacion)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginal)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fdCarga).HasColumnType("datetime");
            });

            modelBuilder.Entity<ResguardoTelefoniaCJF>(entity =>
            {
                entity.Property(e => e.Adscripcion)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.Clave)
                    .IsRequired()
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.DireccionInmueble)
                    .IsRequired()
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.FechaBaja).HasColumnType("datetime");

                entity.Property(e => e.FechaCarga).HasColumnType("datetime");

                entity.Property(e => e.FechaResguardo).HasColumnType("datetime");

                entity.Property(e => e.GuidValidacion)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.IMEI)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Marca)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.Modelo)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.NombreCompleto)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.NombreInmueble)
                    .IsRequired()
                    .HasMaxLength(400)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroDeLinea)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NumeroExpediente)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.Perfil)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.Puesto)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SIM)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcContactoAlterno)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.fcReporte)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fdInicioPago).HasColumnType("datetime");
            });

            modelBuilder.Entity<RetiroImpKonika>(entity =>
            {
                entity.HasKey(e => e.pkRetiroImpKonika);

                entity.Property(e => e.fcCiudad)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcCodigoPostal)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.fcColonia)
                    .HasMaxLength(160)
                    .IsUnicode(false);

                entity.Property(e => e.fcDomicilio)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcEdificio)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.fcEstado)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.fcGuidValidacion)
                    .HasMaxLength(120)
                    .IsUnicode(false);

                entity.Property(e => e.fcInmueble)
                    .HasMaxLength(190)
                    .IsUnicode(false);

                entity.Property(e => e.fcModelo)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.fcObservaciones)
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.fcSerie)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.fcTipo)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioLiberacion)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdCargado).HasColumnType("datetime");

                entity.Property(e => e.fdLiberacionEquipo).HasColumnType("datetime");

                entity.Property(e => e.fdResguardo).HasColumnType("datetime");
            });

            modelBuilder.Entity<RetiroImpKonikaDocBajaOp>(entity =>
            {
                entity.HasKey(e => e.pkRetiroImpKonikaDocBajaOp);

                entity.Property(e => e.fcGuid)
                    .IsRequired()
                    .HasMaxLength(120)
                    .IsUnicode(false);

                entity.Property(e => e.fcGuidContadores)
                    .HasMaxLength(120)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginal)
                    .IsRequired()
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.fcNombreOriginalCont)
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fcUsuarioContadores)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdCarga).HasColumnType("datetime");

                entity.Property(e => e.fdContadores).HasColumnType("datetime");
            });

            modelBuilder.Entity<SalidaImpKonica>(entity =>
            {
                entity.HasKey(e => e.pkSalidaImpKonica);

                entity.Property(e => e.fcUsuario)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.fdRegistroInsert).HasColumnType("datetime");

                entity.Property(e => e.fdRetiro).HasColumnType("datetime");
            });

            modelBuilder.Entity<ServicioInmueble>(entity =>
            {
                entity.HasKey(e => e.fiClave);
            });

            modelBuilder.Entity<TipoSangre>(entity =>
            {
                entity.HasKey(e => e.pkTipoSangre);

                entity.Property(e => e.fcNombre)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.fdFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.fdInicioVigencia).HasColumnType("datetime");
            });

            modelBuilder.Entity<UnidadCJF>(entity =>
            {
                entity.Property(e => e.FechaFinVigencia).HasColumnType("datetime");

                entity.Property(e => e.FechaInicioVigencia).HasColumnType("datetime");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });
        }
    }
}
