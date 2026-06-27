using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Models
{
    // Variante concreta de Vehicle para motocicletas: posee 2 neumáticos
    // y un límite de combustible reducido (5 unidades) respecto al valor por defecto.
    public class Motocycle : Vehicle
    {
        public override int Tires { get => 2; }

        public Motocycle(string color, string brand, string model) : base(color,brand,model, 5)
        {

        }
    }
}
