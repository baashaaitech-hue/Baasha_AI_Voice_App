import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateScriptRequest, Script, UpdateScriptRequest } from '../../shared/models/script.model';

@Injectable({ providedIn: 'root' })
export class ScriptService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/scripts`;

  getScripts(): Observable<Script[]> {
    return this.http.get<Script[]>(this.base);
  }

  createScript(request: CreateScriptRequest): Observable<Script> {
    return this.http.post<Script>(this.base, request);
  }

  updateScript(id: string, request: UpdateScriptRequest): Observable<Script> {
    return this.http.put<Script>(`${this.base}/${id}`, request);
  }

  deleteScript(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
