using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Repositories
{
    // Implementación concreta del repositorio que almacena vehículos en una lista
    // en memoria. Al registrarse como Singleton en el contenedor de DI, garantiza
    // que la colección persista durante todo el ciclo de vida de la aplicación.
    public class MyVehiclesRepository : IVehicleRepository
    {
        private readonly ICollection<Vehicle> _memoryCollection;

        public MyVehiclesRepository()
        {
            _memoryCollection = new List<Vehicle>();
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _memoryCollection.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
           return  _memoryCollection.FirstOrDefault(item => item.ID.Equals(new Guid(id)));
        }

        public ICollection<Vehicle> GetVehicles()
        {
            return _memoryCollection;
        }

        
    }
}
