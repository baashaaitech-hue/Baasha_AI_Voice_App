import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { TenantService } from '../../../../core/services/tenant.service';
import { PlanService } from '../../../../core/services/plan.service';
import { Tenant, CreateTenantResponse } from '../../../../shared/models/tenant.model';
import { Plan } from '../../../../shared/models/plan.model';

@Component({
  selector: 'app-clients',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './clients.component.html',
  styleUrls: ['./clients.component.scss'],
})
export class ClientsComponent implements OnInit {
  private tenantSvc = inject(TenantService);
  private planSvc = inject(PlanService);
  private fb = inject(FormBuilder);

  tenants = signal<Tenant[]>([]);
  plans = signal<Plan[]>([]);
  totalCount = signal(0);
  currentPage = signal(1);
  totalPages = signal(1);
  isLoading = signal(false);
  showModal = signal(false);
  isSubmitting = signal(false);
  searchTerm = signal('');
  createdCredentials = signal<CreateTenantResponse | null>(null);
  logoPreview = signal<string | null>(null);

  readonly languageOptions = [
    { code: 'en', label: 'English' },
    { code: 'ta', label: 'Tamil' },
    { code: 'hi', label: 'Hindi' },
    { code: 'ml', label: 'Malayalam' },
    { code: 'te', label: 'Telugu' },
  ];

  onboardForm = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    contactEmail: ['', [Validators.required, Validators.email]],
    contactPhone: ['', [Validators.required]],
    planId: ['', Validators.required],
    defaultLanguage: ['en', Validators.required],
    supportedLanguages: [['en']],
    concurrencyLimit: [3, [Validators.required, Validators.min(1), Validators.max(10)]],
    adminFirstName: ['', Validators.required],
    adminLastName: ['', Validators.required],
  });

  ngOnInit() {
    this.loadPlans();
    this.loadTenants();
  }

  loadPlans() {
    this.planSvc.getAll().subscribe(plans => this.plans.set(plans));
  }

  loadTenants() {
    this.isLoading.set(true);
    this.tenantSvc.getAll(this.currentPage(), 10, this.searchTerm() || undefined).subscribe({
      next: res => {
        this.tenants.set(res.items);
        this.totalCount.set(res.totalCount);
        this.totalPages.set(res.totalPages);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  onSearch(event: Event) {
    this.searchTerm.set((event.target as HTMLInputElement).value);
    this.currentPage.set(1);
    this.loadTenants();
  }

  onPageChange(page: number) {
    this.currentPage.set(page);
    this.loadTenants();
  }

  openModal() {
    this.onboardForm.reset({ defaultLanguage: 'en', supportedLanguages: ['en'], concurrencyLimit: 3 });
    this.createdCredentials.set(null);
    this.logoPreview.set(null);
    this.showModal.set(true);
  }

  closeModal() {
    this.showModal.set(false);
    this.createdCredentials.set(null);
    this.logoPreview.set(null);
  }

  onLogoSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => this.logoPreview.set(reader.result as string);
    reader.readAsDataURL(file);
  }

  onSubmit() {
    if (this.onboardForm.invalid) return;
    this.isSubmitting.set(true);
    const val = this.onboardForm.value;

    this.tenantSvc.create({
      name: val.name!,
      contactEmail: val.contactEmail!,
      contactPhone: val.contactPhone!,
      planId: val.planId!,
      defaultLanguage: val.defaultLanguage!,
      supportedLanguages: val.supportedLanguages ?? ['en'],
      concurrencyLimit: val.concurrencyLimit!,
      adminFirstName: val.adminFirstName!,
      adminLastName: val.adminLastName!,
      logoUrl: this.logoPreview(),
    }).subscribe({
      next: (res) => {
        this.createdCredentials.set(res);
        this.isSubmitting.set(false);
        this.loadTenants();
      },
      error: () => this.isSubmitting.set(false),
    });
  }

  toggleStatus(tenant: Tenant) {
    this.tenantSvc.toggleStatus(tenant.id, !tenant.isActive).subscribe(() => this.loadTenants());
  }

  toggleLanguage(lang: string) {
    const current: string[] = this.onboardForm.get('supportedLanguages')?.value ?? [];
    const updated = current.includes(lang) ? current.filter(l => l !== lang) : [...current, lang];
    if (updated.length > 0) this.onboardForm.patchValue({ supportedLanguages: updated });
  }

  isLangSelected(lang: string): boolean {
    return (this.onboardForm.get('supportedLanguages')?.value ?? []).includes(lang);
  }

  getPlanName(planId: string): string {
    return this.plans().find(p => p.id === planId)?.name ?? '';
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages() }, (_, i) => i + 1);
  }

  get activeCount(): number {
    return this.tenants().filter(t => t.isActive).length;
  }
}
