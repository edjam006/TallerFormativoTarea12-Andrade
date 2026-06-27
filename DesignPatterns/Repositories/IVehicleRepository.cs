using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Repositories
{
    // Abstracción del repositorio de vehículos que sigue el principio de
    // inversión de dependencias (DIP). Permite intercambiar la implementación
    // concreta (memoria, base de datos, etc.) sin afectar al consumidor.
    public interface IVehicleRepository
    {
        ICollection<Vehicle> GetVehicles();

        void AddVehicle(Vehicle vehicle);

        Vehicle Find(string id);

    }
}
