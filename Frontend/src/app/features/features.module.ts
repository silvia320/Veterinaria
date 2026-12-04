import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared.module';
import { MascotaFormComponent } from './mascotas/mascotas-form.component';
import { MascotaListComponent } from './mascotas/mascotas-list.component';
import { ConsultaFormComponent } from './consultas/consultas-form.component';
import { ConsultaListComponent } from './consultas/consultas-list.component';

@NgModule({
  declarations: [
    MascotaListComponent, MascotaFormComponent,
    ConsultaListComponent, ConsultaFormComponent,
  ],
  imports: [SharedModule]
})
export class FeaturesModule {}