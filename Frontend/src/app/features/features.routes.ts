import { Routes } from '@angular/router';
import { MascotaListComponent } from './mascotas/mascotas-list.component';
import { ConsultaListComponent } from './consultas/consultas-list.component';

export const FEATURE_ROUTES: Routes = [
  { path: 'mascotas', component: MascotaListComponent },
  { path: 'consultas', component: ConsultaListComponent },
];