import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { TooltipModule } from 'primeng/tooltip';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { LeadsService } from '../../../../core/services/leads.service';
import { Lead, LeadStatus, LeadsFilter, PaginatedResult } from '../../../../shared/models/lead.model';
import { TableLazyLoadEvent } from 'primeng/table';

@Component({
  selector: 'app-lead-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    TableModule, TooltipModule, DropdownModule,
    CalendarModule, InputTextModule, ButtonModule, TagModule,
  ],
  templateUrl: './lead-list.component.html',
  styleUrls: ['./lead-list.component.scss'],
})
export class LeadListComponent implements OnInit {
  private leadsService = inject(LeadsService);

  result = signal<PaginatedResult<Lead> | null>(null);
  loading = signal(true);
  exporting = signal(false);

  // Filters
  search = signal('');
  statusFilter = signal<LeadStatus | ''>('');
  languageFilter = signal('');
  dateFrom = signal<Date | null>(null);
  dateTo = signal<Date | null>(null);

  page = signal(1);
  pageSize = signal(20);

  readonly statusOptions = [
    { label: 'All Statuses', value: '' },
    { label: 'Queued', value: 'Queued' },
    { label: 'In Progress', value: 'InProgress' },
    { label: 'Completed', value: 'Completed' },
    { label: 'Failed', value: 'Failed' },
  ];

  readonly languageOptions = [
    { label: 'All Languages', value: '' },
    { label: 'English', value: 'en' },
    { label: 'Tamil', value: 'ta' },
    { label: 'Hindi', value: 'hi' },
    { label: 'Malayalam', value: 'ml' },
    { label: 'Telugu', value: 'te' },
  ];

  readonly leads = computed(() => this.result()?.items ?? []);
  readonly totalRecords = computed(() => this.result()?.totalCount ?? 0);

  ngOnInit(): void { this.loadLeads(); }

  loadLeads(): void {
    this.loading.set(true);
    const filter = this.buildFilter();

    this.leadsService.getLeads(filter).subscribe({
      next: data => { this.result.set(data); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
  }

  onPageChange(event: TableLazyLoadEvent): void {
    const first = event.first ?? 0;
    const rows = event.rows ?? this.pageSize();
    this.page.set(Math.floor(first / rows) + 1);
    this.pageSize.set(rows);
    this.loadLeads();
  }

  applyFilters(): void {
    this.page.set(1);
    this.loadLeads();
  }

  clearFilters(): void {
    this.search.set('');
    this.statusFilter.set('');
    this.languageFilter.set('');
    this.dateFrom.set(null);
    this.dateTo.set(null);
    this.page.set(1);
    this.loadLeads();
  }

  exportLeads(): void {
    this.exporting.set(true);
    const filter = this.buildFilter();

    this.leadsService.exportLeads(filter).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `leads-${new Date().toISOString().slice(0, 10)}.xlsx`;
        a.click();
        URL.revokeObjectURL(url);
        this.exporting.set(false);
      },
      error: () => this.exporting.set(false),
    });
  }

  statusSeverity(status: string): 'success' | 'info' | 'warn' | 'danger' | 'secondary' {
    const map: Record<string, 'success' | 'info' | 'warn' | 'danger' | 'secondary'> = {
      Completed: 'success', InProgress: 'info', Queued: 'secondary', Failed: 'danger'
    };
    return map[status] ?? 'secondary';
  }

  private buildFilter(): LeadsFilter {
    return {
      page: this.page(),
      pageSize: this.pageSize(),
      status: this.statusFilter() || undefined,
      language: this.languageFilter() || undefined,
      search: this.search() || undefined,
      dateFrom: this.dateFrom()?.toISOString().slice(0, 10),
      dateTo: this.dateTo()?.toISOString().slice(0, 10),
    };
  }
}
