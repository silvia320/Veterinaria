import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Consulta } from '../../models/consultas';
import { Lookup } from '../../models/lookup';
import { ConsultaService } from '../../services/consultas.service';
import { errorText, fromIsoDate, showServerErrors, toIsoDate, withSeconds } from '../../shared/form-utils';
import { MascotaService } from '../../services/mascotas.service';

@Component({
  selector: 'app-consultas-form',
  templateUrl: './consultas-form.component.html',
  standalone: false
})
export class ConsultaFormComponent implements OnInit {
  private readonly service = inject(ConsultaService);
  private readonly dialogRef = inject<MatDialogRef<ConsultaFormComponent, boolean>>(MatDialogRef);
  private readonly data = inject<{ item: Consulta | null; fixed: Record<string, unknown> }>(MAT_DIALOG_DATA);
  private readonly mascotaService = inject(MascotaService);

  readonly isEdit = !!this.data.item;
  readonly errorText = errorText;
  saving = false;
  serverMessage: string | null = null;

  optMascotas: Lookup[] = [];

  form = new FormGroup({
    MascotaId: new FormControl<number | null>(null, [Validators.required]),
    Fecha: new FormControl<string | null>(''),
    Veterinario: new FormControl<string | null>('', [Validators.required, Validators.maxLength(100)]),
    Diagnostico: new FormControl<string | null>('', [Validators.required]),
    Tratamiento: new FormControl<string | null>(''),
    Costo: new FormControl<number | null>(null),
  });

  ngOnInit(): void {
    this.mascotaService.lookup().subscribe(items => (this.optMascotas = items));

    const item = this.data.item;
    if (item) {
      this.form.patchValue({
        ...item,
        Fecha: item.Fecha ? item.Fecha.slice(0, 16) : '',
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
    const body: Consulta = {
      MascotaId: v.MascotaId!,
      Fecha: v.Fecha ? withSeconds(v.Fecha) : null,
      Veterinario: v.Veterinario ?? '',
      Diagnostico: v.Diagnostico ?? '',
      Tratamiento: v.Tratamiento || null,
      Costo: v.Costo!,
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