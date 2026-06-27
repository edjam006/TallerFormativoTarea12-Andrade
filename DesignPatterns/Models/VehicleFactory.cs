namespace DesignPatterns.Models
{
    // Ejercicio 3: Aplicación del patrón creacional Factory Method.
    // Esta clase abstracta actúa como creador base, definiendo el contrato
    // de fabricación que cada subclase concreta debe implementar.
    public abstract class VehicleFactory
    {
        public abstract Vehicle CreateVehicle();
    }
}
