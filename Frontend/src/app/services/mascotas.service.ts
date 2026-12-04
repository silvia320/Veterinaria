import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AppConfigService } from '../config/app-config.service';
import { Mascota } from '../models/mascotas';
import { Lookup } from '../models/lookup';

@Injectable({ providedIn: 'root' })
export class MascotaService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(AppConfigService).apiUrl}/api/mascotas`;

  list(filter?: Record<string, string | number>): Observable<Mascota[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filter ?? {})) { params = params.set(key, String(value)); }
    return this.http.get<Mascota[]>(this.url, { params });
  }

  get(id: number): Observable<Mascota> { return this.http.get<Mascota>(`${this.url}/${id}`); }
  create(item: Mascota): Observable<Mascota> { return this.http.post<Mascota>(this.url, item); }
  update(id: number, item: Mascota): Observable<Mascota> { return this.http.put<Mascota>(`${this.url}/${id}`, item); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
  lookup(): Observable<Lookup[]> { return this.http.get<Lookup[]>(`${this.url}/lookup`); }
}