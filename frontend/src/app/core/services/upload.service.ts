import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class UploadService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/excel`;

  uploadFile(file: File, language = 'en'): Observable<{ jobId: string }> {
    const form = new FormData();
    form.append('file', file, file.name);
    return this.http.post<{ jobId: string }>(
      `${this.base}/upload?language=${language}`, form
    );
  }

  downloadTemplate(): Observable<Blob> {
    return this.http.get(`${this.base}/template`, { responseType: 'blob' });
  }
}
