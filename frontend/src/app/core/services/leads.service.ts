import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Lead, LeadsFilter, PaginatedResult } from '../../shared/models/lead.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class LeadsService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/leads`;

  getLeads(filter: LeadsFilter): Observable<PaginatedResult<Lead>> {
    let params = new HttpParams()
      .set('page', filter.page)
      .set('pageSize', filter.pageSize);

    if (filter.status) params = params.set('status', filter.status);
    if (filter.language) params = params.set('language', filter.language);
    if (filter.dateFrom) params = params.set('dateFrom', filter.dateFrom);
    if (filter.dateTo) params = params.set('dateTo', filter.dateTo);
    if (filter.search) params = params.set('search', filter.search);

    return this.http.get<PaginatedResult<Lead>>(this.base, { params });
  }

  exportLeads(filter: Omit<LeadsFilter, 'page' | 'pageSize'>): Observable<Blob> {
    let params = new HttpParams();
    if (filter.status) params = params.set('status', filter.status);
    if (filter.language) params = params.set('language', filter.language);
    if (filter.dateFrom) params = params.set('dateFrom', filter.dateFrom);
    if (filter.dateTo) params = params.set('dateTo', filter.dateTo);

    return this.http.get(`${this.base}/export`, { params, responseType: 'blob' });
  }
}
