import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DashboardStats, SuperAdminStats } from '../../shared/models/upload.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private http = inject(HttpClient);

  getStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${environment.apiUrl}/dashboard/stats`);
  }

  getSuperAdminStats(): Observable<SuperAdminStats> {
    return this.http.get<SuperAdminStats>(`${environment.apiUrl}/dashboard/superadmin-stats`);
  }
}
