using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Infraestructure.DependencyInjection
{
    // Módulo de configuración de servicios que centraliza el registro de dependencias
    // en el contenedor IoC, respetando el principio abierto/cerrado (OCP).
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Opción para conectar con base de datos real (actualmente deshabilitada)
            //services.AddTransient<IVehicleRepository, DBVehicleRepository>();
            
            // Ejercicio 1: Se aplica el patrón Singleton junto con Repository.
            // El registro como Singleton asegura que exista una única instancia
            // del repositorio en memoria compartida a lo largo de todas las solicitudes HTTP.
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
