using DGSG.Core.Interfaces.Repositories;
using DGSG.Infraestructure;
using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.Repositories;
using DGSG.Infraestructure.RepositoriesEF;
using DGSG.Web.Seguridad;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DGSG.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            //services.Configure<CookiePolicyOptions>(options =>
            //{
            //    // This lambda determines whether user consent for non-essential cookies is needed for a given request.
            //    options.CheckConsentNeeded = context => true;
            //    options.MinimumSameSitePolicy = SameSiteMode.None;
            //});

            services.AddAuthentication(IISDefaults.AuthenticationScheme);

            services.AddAuthorization(options =>
            {
                options.AddPolicy("policyEmpleado", policy =>
                   policy.RequireClaim("p1", "Empleado"));

                options.AddPolicy("policyAdministrador", policy =>
                   policy.RequireClaim("p2", "Administrador"));

                options.AddPolicy("policyDirector", policy =>
                   policy.RequireClaim("p3", "Director"));

                options.AddPolicy("policyAdministradorServ", policy =>
                   policy.RequireClaim("p4", "AdministradorServ"));

                options.AddPolicy("policyAdministradorSharp", policy =>
                   policy.RequireClaim("p5", "AdministradorSharp"));
            });

            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(5);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            //services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            //        .AddCookie(options =>
            //        {
            //            options.Cookie.HttpOnly = true;
            //            options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
            //            options.Cookie.Name = "dgsg.AuthCookieAspNetCore";
            //            options.LoginPath = "/Home/Login";
            //            options.LogoutPath = "/Home/Logout";
            //            options.Events.OnRedirectToLogin = (context) =>
            //            {
            //                context.Response.StatusCode = 401;
            //                return Task.CompletedTask;
            //            };
            //        });

            services.AddMvc(options =>
            {

            }).SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddDbContext<HerramientasContext>(opts =>
                    opts.UseSqlServer(Configuration.GetConnectionString("DatabaseConnection")));

            services.AddScoped<IResguardoRepository, ResguardoRepository>();
            services.AddScoped<IUsuarioSistemaRepository, UsuarioSistemaRepository>();
            services.AddScoped<IGraficasRepository, GraficasRepository>();

            //EF
            services.AddDbContext<BD_HerramientasDGSGContext>(opts =>
                    opts.UseSqlServer(Configuration.GetConnectionString("DatabaseConnection")));

            services.AddScoped<ITableroAdministradorRepository, TableroAdministradorRepository>();
            services.AddScoped<IPivotRepository, PivotRepository>();
            services.AddScoped<IAdministradorRepository, AdministradorRepository>();
            services.AddScoped<IInmuebleRepository, InmuebleRepository>();
            services.AddScoped<IImpresorasRepository, ImpresorasRepository>();
            services.AddScoped<ISharpRepository, SharpRepository>();
            services.AddScoped<IComedorRepository, ComedorRepository>();
            services.AddScoped<IAdministradorServRepository, AdministradorServRepository>();
            services.AddScoped<ITableroAdministradorSharp, TableroAdministradorSharp>();

            //services.AddTransient<IHerramientasContext, HerramientasContext>();

            //plantilla
            services.AddDbContext<PlantillaContext>(opts =>
                    opts.UseSqlServer(Configuration.GetConnectionString("PlantillaConnection")));
            services.AddScoped<IPlantillaRepository, PlantillaRepository>();

            services.AddScoped<IClaimsTransformation, MyClaimsTransformer>();

            //Plantilla
            services.AddDbContext<PlantillaContext>(opts =>
                    opts.UseSqlServer(Configuration.GetConnectionString("PlantillaConnection")));

            services.AddScoped<IDirectorRepository, DirectorRepository>();

            //AD
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture("es-MX");
                //By default the below will be set to whatever the server culture is. 
                options.SupportedCultures = new List<CultureInfo> { new CultureInfo("es-MX") };

                options.RequestCultureProviders = new List<IRequestCultureProvider>();
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                //app.UseHsts();
            }

            //app.UseHttpsRedirection();
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = (context) =>
                {
                    var headers = context.Context.Response.GetTypedHeaders();

                    headers.CacheControl = new Microsoft.Net.Http.Headers.CacheControlHeaderValue
                    {
                        Public = true,
                        MaxAge = TimeSpan.FromDays(60)
                    };
                }
            });

            //app.UseCookiePolicy();
            app.UseSession();
            app.UseAuthentication();
            app.UseRequestLocalization();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}/{vista?}/{vista2?}");
            });
        }
    }

    //public class SlugifyParameterTransformer : IOutboundParameterTransformer
    //{
    //    public string TransformOutbound(object value)
    //    {
    //        if (value == null) { return null; }

    //        // Slugify value
    //        return Regex.Replace(value.ToString(), "([a-z])([A-Z])", "$1-$2").ToLower();
    //    }
    //}
}
