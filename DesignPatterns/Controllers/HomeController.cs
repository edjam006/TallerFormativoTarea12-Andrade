using DesignPatterns.Models;
using DesignPatterns.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Controllers
{
    // Controlador principal que gestiona las operaciones sobre vehículos,
    // aplicando principios de inversión de dependencias (DIP) al recibir
    // la abstracción IVehicleRepository mediante inyección en el constructor.
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IVehicleRepository _vehicleRepository;

        public HomeController(IVehicleRepository vehicleRepository,ILogger<HomeController> logger)
        {
            _logger = logger;
            _vehicleRepository = vehicleRepository;
        }

        public IActionResult Index()
        {
            // Se construye el ViewModel con la lista completa de vehículos almacenados
            var vista = new HomeViewModel();
            vista.Vehicles = _vehicleRepository.GetVehicles();
            string mensajeError = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = mensajeError;

            return View(vista);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            // Ejercicio 4: Aplicación del patrón Builder para ensamblar un automóvil
            // paso a paso, permitiendo configurar cada atributo de forma encadenada.
            var constructor = new CarBuilder();
            var deportivo = constructor
                            .SetBrand("Ford")
                            .SetModel("Mustang")
                            .SetColor("red")
                            .SetYear(DateTime.Now.Year)
                            .AddExtraProperty("Horsepower", 450)
                            .Build();
            
            _vehicleRepository.AddVehicle(deportivo);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            // Ejercicio 4: Aplicación del patrón Factory Method para delegar la
            // creación del objeto concreto a una subclase especializada (FordEscapeFactory).
            VehicleFactory fabricaConcreta = new FordEscapeFactory();
            var todoterreno = fabricaConcreta.CreateVehicle();
            
            _vehicleRepository.AddVehicle(todoterreno);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var automovil = _vehicleRepository.Find(id);
                automovil.StartEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
          
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {

            try
            {
                var automovil = _vehicleRepository.Find(id);
                automovil.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var automovil = _vehicleRepository.Find(id);
                automovil.StopEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
           
           
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
