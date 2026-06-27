namespace DesignPatterns.Models
{
    // Ejercicio 3: Subclase concreta del patrón Factory Method.
    // Encapsula la lógica de instanciación de un Ford Escape color rojo,
    // desacoplando al cliente del proceso de creación específico.
    public class FordEscapeFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle()
        {
            return new Car("red", "Ford", "Escape");
        }
    }
}
