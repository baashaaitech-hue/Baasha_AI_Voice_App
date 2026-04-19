import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { CreateTenantRequest, CreateTenantResponse, PaginatedResponse, Tenant } from '../../shared/models/tenant.model';

@Injectable({ providedIn: 'root' })
export class TenantService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/admin/tenants`;

  getAll(page = 1, pageSize = 10, search?: string, isActive?: boolean) {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search) params = params.set('search', search);
    if (isActive !== undefined) params = params.set('isActive', isActive);
    return this.http.get<PaginatedResponse<Tenant>>(this.base, { params });
  }

  create(request: CreateTenantRequest) {
    return this.http.post<CreateTenantResponse>(this.base, request);
  }

  toggleStatus(id: string, isActive: boolean) {
    return this.http.patch(`${this.base}/${id}/status`, isActive);
  }
}
