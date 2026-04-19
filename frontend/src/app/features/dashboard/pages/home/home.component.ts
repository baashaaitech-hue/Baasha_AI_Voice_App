import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DashboardService } from '../../../../core/services/dashboard.service';
import { AuthService } from '../../../../core/services/auth.service';
import { DashboardStats, SuperAdminStats } from '../../../../shared/models/upload.model';
import { StatCardComponent } from '../../../../shared/components/stat-card/stat-card.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, StatCardComponent],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
})
export class HomeComponent implements OnInit {
  private dashboardService = inject(DashboardService);
  private auth = inject(AuthService);

  readonly isSuperAdmin = this.auth.isSuperAdmin;

  stats = signal<DashboardStats | null>(null);
  superAdminStats = signal<SuperAdminStats | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    if (this.isSuperAdmin()) {
      this.dashboardService.getSuperAdminStats().subscribe({
        next: data => { this.superAdminStats.set(data); this.loading.set(false); },
        error: () => { this.error.set('Failed to load system stats.'); this.loading.set(false); },
      });
    } else {
      this.dashboardService.getStats().subscribe({
        next: data => { this.stats.set(data); this.loading.set(false); },
        error: () => { this.error.set('Failed to load stats.'); this.loading.set(false); },
      });
    }
  }

  get conversionRate(): string {
    const s = this.stats();
    if (!s || s.totalLeads === 0) return '0%';
    const completed = s.totalLeads - s.failedLeads - s.processingUploads;
    return `${Math.round((completed / s.totalLeads) * 100)}%`;
  }

  statusColor(status: string): string {
    const map: Record<string, string> = {
      Completed: 'success', PartialSuccess: 'warning',
      Processing: 'info', Failed: 'error', Pending: 'secondary'
    };
    return map[status] ?? 'secondary';
  }
}
