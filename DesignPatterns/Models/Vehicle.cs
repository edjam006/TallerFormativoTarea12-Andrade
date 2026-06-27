using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Models
{
    // Clase abstracta que centraliza el comportamiento compartido de todos los vehículos.
    // Implementa la interfaz IVehicle respetando el principio de segregación de interfaces (ISP).
    public abstract class Vehicle : IVehicle
    {
        #region Campos internos
        private bool _isEngineOn { get; set; }
        #endregion

        #region Atributos del vehículo
        public readonly Guid ID;
        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Gas { get; set; }
        public double FuelLimit { get; set; }
        
        // Ejercicio 2: Se incorporan el año de fabricación y un mapa de propiedades
        // adicionales para admitir hasta 20 atributos extra sin alterar la estructura principal.
        public int Year { get; set; }
        public Dictionary<string, object> ExtraProperties { get; set; } = new Dictionary<string, object>();

        #endregion

        #region Inicialización

        public Vehicle(string color, string brand, string model, double fuelLimit = 10)
        {
            Color = color;
            ID = Guid.NewGuid();
            Brand = brand;
            FuelLimit = fuelLimit;
            Model = model;
        }

        #endregion

        #region Operaciones del vehículo
        public void AddGas()
        {
            if(Gas <= FuelLimit)
            {
                Gas += 0.1;
            }
            else
            {
                throw new Exception("Tanque lleno - Gas Full");
            }
        }
        public void StartEngine()
        {
            if (_isEngineOn)
            {
                throw new Exception("El motor ya se encuentra encendido");
            }
            if (NeedsGas())
            {
                throw new Exception("Combustible insuficiente. Necesita recargar en estación");
            }
            _isEngineOn = true;
        }

        public bool NeedsGas()
        {
            return !(Gas > 0);
        }

        public bool IsEngineOn()
        {
            return _isEngineOn;
        }

        public void StopEngine()
        {
            if (!_isEngineOn)
            {
                throw new Exception("El motor ya está detenido");
            }

            _isEngineOn = false;
        }

        #endregion

    }
}
