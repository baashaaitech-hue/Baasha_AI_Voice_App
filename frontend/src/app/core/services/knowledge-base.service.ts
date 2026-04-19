import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { KnowledgeDocument } from '../../shared/models/knowledge-base.model';

@Injectable({ providedIn: 'root' })
export class KnowledgeBaseService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/knowledge-base`;

  getDocuments(): Observable<KnowledgeDocument[]> {
    return this.http.get<KnowledgeDocument[]>(this.base);
  }

  uploadDocument(file: File): Observable<{ documentId: string }> {
    const form = new FormData();
    form.append('file', file, file.name);
    return this.http.post<{ documentId: string }>(`${this.base}/upload`, form);
  }

  deleteDocument(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
