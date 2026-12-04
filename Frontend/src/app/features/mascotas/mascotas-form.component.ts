import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Mascota } from '../../models/mascotas';
import { Lookup } from '../../models/lookup';
import { MascotaService } from '../../services/mascotas.service';
import { errorText, fromIsoDate, showServerErrors, toIsoDate, withSeconds } from '../../shared/form-utils';

@Component({
  selector: 'app-mascotas-form',
  templateUrl: './mascotas-form.component.html',
  standalone: false
})
export class MascotaFormComponent implements OnInit {
  private readonly service = inject(MascotaService);
  private readonly dialogRef = inject<MatDialogRef<MascotaFormComponent, boolean>>(MatDialogRef);
  private readonly data = inject<{ item: Mascota | null; fixed: Record<string, unknown> }>(MAT_DIALOG_DATA);

  readonly isEdit = !!this.data.item;
  readonly errorText = errorText;
  saving = false;
  serverMessage: string | null = null;

  form = new FormGroup({
    Nombre: new FormControl<string | null>('', [Validators.required, Validators.maxLength(60)]),
    Especie: new FormControl<string | null>('', [Validators.required, Validators.maxLength(40)]),
    Raza: new FormControl<string | null>('', [Validators.maxLength(60)]),
    FechaNacimiento: new FormControl<Date | null>(null),
    Peso: new FormControl<number | null>(null),
    Activa: new FormControl<boolean>(true, { nonNullable: true }),
  });

  ngOnInit(): void {

    const item = this.data.item;
    if (item) {
      this.form.patchValue({
        ...item,
        FechaNacimiento: item.FechaNacimiento ? fromIsoDate(item.FechaNacimiento) : null,
      });
    }
    for (const [prop, value] of Object.entries(this.data.fixed)) {
      this.form.get(prop)?.setValue(value);
      this.form.get(prop)?.disable();
    }
  }

  save(): void {
    this.serverMessage = null;
    this.form.markAllAsTouched();
    if (this.form.invalid) { return; }

    const v = this.form.getRawValue();
    const body: Mascota = {
      Nombre: v.Nombre ?? '',
      Especie: v.Especie ?? '',
      Raza: v.Raza || null,
      FechaNacimiento: v.FechaNacimiento ? toIsoDate(v.FechaNacimiento) : null,
      Peso: v.Peso ?? null,
      Activa: v.Activa,
    };
    if (this.data.item) { body.Id = this.data.item.Id; }

    this.saving = true;
    const request = this.data.item ? this.service.update(this.data.item.Id!, body) : this.service.create(body);
    request.subscribe({
      next: () => { this.saving = false; this.dialogRef.close(true); },
      error: (e: HttpErrorResponse) => { this.saving = false; this.serverMessage = showServerErrors(this.form, e); }
    });
  }

  cancel(): void { this.dialogRef.close(false); }
}