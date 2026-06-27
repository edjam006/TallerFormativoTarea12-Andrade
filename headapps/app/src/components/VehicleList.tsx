import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { VehicleService } from "@/lib/services/vehicle";
import { Vehicle } from "@/lib/types/vehicle";

// Componente servidor que consulta y renderiza la tabla de vehículos registrados.
// Al ser un Server Component, la obtención de datos ocurre en el servidor
// sin necesidad de efectos ni estados del lado del cliente.
export const VehicleList = async () => {
  async function obtenerVehiculos(): Promise<Vehicle[]> {
    const servicio = new VehicleService();
    return servicio.all();
  }

  const listaVehiculos = await obtenerVehiculos();
  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>ID</TableHead>
          <TableHead>Brand</TableHead>
          <TableHead>Model</TableHead>
          <TableHead>Year</TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {listaVehiculos.map((auto) => (
          <TableRow key={auto.id}>
            <TableCell>{auto.id}</TableCell>
            <TableCell>{auto.brand}</TableCell>
            <TableCell>{auto.model}</TableCell>
            <TableCell>{auto.year}</TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  );
};
