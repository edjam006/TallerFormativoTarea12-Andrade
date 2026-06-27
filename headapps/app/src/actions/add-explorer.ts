"use server";

import { VehicleService } from "@/lib/services/vehicle";
import { Vehicle } from "@/lib/types/vehicle";
import { v4 as uuid } from "uuid";
import { revalidatePath } from "next/cache";

// Ejercicio 5: Server Action que permite agregar un vehículo Explorer
// desde la interfaz de Next.js, delegando la persistencia al servicio centralizado.
export async function addExplorer() {
 // Se instancia el servicio y se registra el nuevo vehículo con un identificador único
 const vehicleService = new VehicleService();
 vehicleService.add({
   id: uuid(),
   brand: "Ford",
   model: "Explorer",
   year: 2025
  } as Vehicle);
  
  // Invalida la caché de la ruta principal para reflejar el cambio de inmediato
  revalidatePath("/");
}
