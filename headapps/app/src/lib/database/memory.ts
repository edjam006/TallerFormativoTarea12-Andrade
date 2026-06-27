import { Vehicle } from "../types/vehicle";

// Ejercicio 5: Implementación del patrón Singleton adaptado a Next.js.
// MemoryDatabase conserva los vehículos en memoria durante toda la ejecución del servidor.
// Se recurre a globalThis para que la instancia sobreviva a las recargas en caliente (HMR)
// propias del entorno de desarrollo.
export class MemoryDatabase {
  vehicles: Vehicle[] = [];
  
  private constructor() {
    this.vehicles = [];
  }

  static get instance() {
    // Almacenamos la referencia en el ámbito global para persistir entre módulos
    const globalRef = globalThis as any;
    if (!globalRef._memoryDatabaseInstance) {
      globalRef._memoryDatabaseInstance = new MemoryDatabase();
    }
    return globalRef._memoryDatabaseInstance;
  }
}

// Exportación de la instancia única del almacén en memoria
export const memoryDatabase = MemoryDatabase.instance;