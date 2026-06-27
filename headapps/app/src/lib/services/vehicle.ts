import { MemoryDatabase } from "../database/memory";
import { Vehicle } from "../types/vehicle";

// Servicio que encapsula las operaciones de consulta y registro de vehículos.
// Sigue el principio de responsabilidad única (SRP) al separar la lógica de
// acceso a datos de los componentes de presentación.
export class VehicleService {
  private almacen = MemoryDatabase.instance;

  all(): Vehicle[]{
    return this.almacen.vehicles;
  }

  add(nuevoVehiculo: Vehicle): void {
    this.almacen.vehicles.push(nuevoVehiculo); 
  }
  
}