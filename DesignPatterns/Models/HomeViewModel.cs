using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Models
{
    // Modelo de vista que transporta la lista de vehículos hacia la interfaz principal
    public class HomeViewModel
    {
        public ICollection<Vehicle> Vehicles { get; set; }
    }
}
