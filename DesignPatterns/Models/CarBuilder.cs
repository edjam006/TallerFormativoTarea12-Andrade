using System;
using System.Collections.Generic;

namespace DesignPatterns.Models
{
    // Ejercicio 2: Implementación del patrón creacional Builder.
    // CarBuilder posibilita la construcción progresiva de instancias Car,
    // encadenando llamadas fluidas para asignar cada característica del vehículo
    // y facilitando la extensión de atributos sin modificar la clase destino.
    public class CarBuilder
    {
        private string _color = "Black";
        private string _brand = "Generic";
        private string _model = "Base";
        private int _year = DateTime.Now.Year;
        private Dictionary<string, object> _extraProperties = new Dictionary<string, object>();

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            _year = year;
            return this;
        }

        public CarBuilder AddExtraProperty(string key, object value)
        {
            _extraProperties[key] = value;
            return this;
        }

        // Ensambla la instancia final de Car con todos los valores previamente configurados
        public Car Build()
        {
            var resultado = new Car(_color, _brand, _model)
            {
                ExtraProperties = _extraProperties,
                Year = _year
            };
            return resultado;
        }
    }
}
