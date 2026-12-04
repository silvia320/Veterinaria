export interface Consulta {
  Id?: number;
  MascotaId: number;
  Fecha?: string | null;
  Veterinario: string;
  Diagnostico: string;
  Tratamiento?: string | null;
  Costo?: number | null;
}