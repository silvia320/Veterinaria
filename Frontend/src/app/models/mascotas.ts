export interface Mascota {
  Id?: number;
  Nombre: string;
  Especie: string;
  Raza?: string | null;
  FechaNacimiento?: string | null;
  Peso?: number | null;
  Activa?: boolean;
}