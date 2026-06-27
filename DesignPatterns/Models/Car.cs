using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Models
{
    // Especialización concreta de Vehicle que representa un automóvil de 4 ruedas.
    // Hereda toda la lógica compartida y solo sobreescribe las características propias.
    public class Car : Vehicle
    {
        public override int Tires { get => 4; }

        public Car(string color, string brand, string model) : base(color, brand, model)
        {

        }
    }
}
