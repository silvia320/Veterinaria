import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AppConfigService } from '../config/app-config.service';
import { Consulta } from '../models/consultas';
import { Lookup } from '../models/lookup';

@Injectable({ providedIn: 'root' })
export class ConsultaService {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(AppConfigService).apiUrl}/api/consultas`;

  list(filter?: Record<string, string | number>): Observable<Consulta[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filter ?? {})) { params = params.set(key, String(value)); }
    return this.http.get<Consulta[]>(this.url, { params });
  }

  get(id: number): Observable<Consulta> { return this.http.get<Consulta>(`${this.url}/${id}`); }
  create(item: Consulta): Observable<Consulta> { return this.http.post<Consulta>(this.url, item); }
  update(id: number, item: Consulta): Observable<Consulta> { return this.http.put<Consulta>(`${this.url}/${id}`, item); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
  lookup(): Observable<Lookup[]> { return this.http.get<Lookup[]>(`${this.url}/lookup`); }
}