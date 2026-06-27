using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Models
{
    // Contrato que establece las operaciones esenciales de cualquier vehículo.
    // Cumple con el principio de segregación de interfaces (ISP) al exponer
    // únicamente los métodos que todo vehículo debe soportar.
    public interface IVehicle
    {
        void StartEngine();

        void StopEngine();

        void AddGas();

        bool NeedsGas();

        bool IsEngineOn();
    }
}
