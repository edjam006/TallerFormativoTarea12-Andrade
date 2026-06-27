using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Repositories
{
    // Implementación alternativa del repositorio orientada a persistencia en base de datos.
    // Actualmente sin implementar; se activará cuando se integre un motor de almacenamiento.
    public class DBVehicleRepository : IVehicleRepository
    {
        public void AddVehicle(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }

        public Vehicle Find(string id)
        {
            throw new NotImplementedException();
        }

        public ICollection<Vehicle> GetVehicles()
        {
            throw new NotImplementedException();
        }
    }
}
