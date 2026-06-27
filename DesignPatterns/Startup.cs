using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesignPatterns.Infraestructure.DependencyInjection;

namespace DesignPatterns
{
    // Clase de arranque que orquesta la inicialización de servicios y el pipeline HTTP.
    // Delega la configuración de dependencias a ServicesConfiguration para mantener
    // la responsabilidad única (SRP) de cada componente.
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // Registra los servicios necesarios en el contenedor de inyección de dependencias.
        public void ConfigureServices(IServiceCollection services)
        {

            var moduloDI = new ServicesConfiguration();
            services.AddControllersWithViews();
            moduloDI.ConfigureServices(services);
        }

        // Establece la cadena de middleware que procesa cada solicitud HTTP entrante.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // El valor predeterminado de HSTS es 30 días. Ajustar para entornos productivos según sea necesario.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

        }
    }
}
