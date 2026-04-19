import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { CreatePlanRequest, Plan, UpdatePlanRequest } from '../../shared/models/plan.model';

@Injectable({ providedIn: 'root' })
export class PlanService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/admin/plans`;

  getAll(activeOnly = true) {
    return this.http.get<Plan[]>(this.base, { params: { activeOnly } });
  }

  create(request: CreatePlanRequest) {
    return this.http.post<Plan>(this.base, request);
  }

  update(id: string, request: UpdatePlanRequest) {
    return this.http.put<Plan>(`${this.base}/${id}`, request);
  }
}
