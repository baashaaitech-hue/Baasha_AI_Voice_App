import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { PlanService } from '../../../../core/services/plan.service';
import { Plan, CreatePlanRequest, UpdatePlanRequest } from '../../../../shared/models/plan.model';

@Component({
  selector: 'app-plans',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './plans.component.html',
  styleUrls: ['./plans.component.scss'],
})
export class PlansComponent implements OnInit {
  private planSvc = inject(PlanService);
  private fb = inject(FormBuilder);

  plans = signal<Plan[]>([]);
  isLoading = signal(true);
  showModal = signal(false);
  isSubmitting = signal(false);
  editingPlan = signal<Plan | null>(null);
  featureInput = signal('');

  planForm = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(50)]],
    description: ['', Validators.maxLength(500)],
    pricePerMonth: [0, [Validators.required, Validators.min(0)]],
    maxConcurrentCalls: [3, [Validators.required, Validators.min(1)]],
    maxLeadsPerMonth: [-1, Validators.required],
    maxUsers: [-1, Validators.required],
    sortOrder: [0],
    includesRAG: [false],
    maxKBDocuments: [0, Validators.min(0)],
    maxScriptVersions: [1, [Validators.required, Validators.min(1)]],
    features: [[] as string[]],
  });

  ngOnInit() {
    this.loadPlans();
  }

  loadPlans() {
    this.isLoading.set(true);
    this.planSvc.getAll(false).subscribe({
      next: plans => { this.plans.set(plans); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  openCreateModal() {
    this.editingPlan.set(null);
    this.planForm.reset({
      name: '', description: '', pricePerMonth: 0,
      maxConcurrentCalls: 3, maxLeadsPerMonth: -1, maxUsers: -1,
      sortOrder: 0, includesRAG: false, maxKBDocuments: 0, maxScriptVersions: 1, features: []
    });
    this.featureInput.set('');
    this.showModal.set(true);
  }

  openEditModal(plan: Plan) {
    this.editingPlan.set(plan);
    this.planForm.patchValue({
      name: plan.name, description: plan.description,
      pricePerMonth: plan.pricePerMonth,
      maxConcurrentCalls: plan.maxConcurrentCalls,
      maxLeadsPerMonth: plan.maxLeadsPerMonth,
      maxUsers: plan.maxUsers,
      sortOrder: plan.sortOrder,
      includesRAG: plan.includesRAG,
      maxKBDocuments: plan.maxKBDocuments,
      maxScriptVersions: plan.maxScriptVersions,
      features: [...plan.features],
    });
    this.featureInput.set('');
    this.showModal.set(true);
  }

  closeModal() {
    this.showModal.set(false);
    this.editingPlan.set(null);
  }

  addFeature() {
    const val = this.featureInput().trim();
    if (!val) return;
    const current: string[] = this.planForm.get('features')?.value ?? [];
    if (!current.includes(val)) {
      this.planForm.patchValue({ features: [...current, val] });
    }
    this.featureInput.set('');
  }

  removeFeature(feature: string) {
    const current: string[] = this.planForm.get('features')?.value ?? [];
    this.planForm.patchValue({ features: current.filter(f => f !== feature) });
  }

  onSubmit() {
    if (this.planForm.invalid) return;
    this.isSubmitting.set(true);
    const val = this.planForm.value;
    const editing = this.editingPlan();

    if (editing) {
      const req: UpdatePlanRequest = {
        name: val.name!, description: val.description ?? '',
        pricePerMonth: val.pricePerMonth!, maxConcurrentCalls: val.maxConcurrentCalls!,
        maxLeadsPerMonth: val.maxLeadsPerMonth!, maxUsers: val.maxUsers!,
        features: val.features ?? [], includesRAG: val.includesRAG ?? false,
        maxKBDocuments: val.maxKBDocuments ?? 0, maxScriptVersions: val.maxScriptVersions ?? 1,
      };
      this.planSvc.update(editing.id, req).subscribe({
        next: () => { this.isSubmitting.set(false); this.closeModal(); this.loadPlans(); },
        error: () => this.isSubmitting.set(false),
      });
    } else {
      const req: CreatePlanRequest = {
        name: val.name!, description: val.description ?? '',
        pricePerMonth: val.pricePerMonth!, maxConcurrentCalls: val.maxConcurrentCalls!,
        maxLeadsPerMonth: val.maxLeadsPerMonth!, maxUsers: val.maxUsers!,
        features: val.features ?? [], sortOrder: val.sortOrder ?? 0,
        includesRAG: val.includesRAG ?? false,
        maxKBDocuments: val.maxKBDocuments ?? 0, maxScriptVersions: val.maxScriptVersions ?? 1,
      };
      this.planSvc.create(req).subscribe({
        next: () => { this.isSubmitting.set(false); this.closeModal(); this.loadPlans(); },
        error: () => this.isSubmitting.set(false),
      });
    }
  }

  onFeatureKeydown(e: KeyboardEvent) {
    if (e.key === 'Enter') { e.preventDefault(); this.addFeature(); }
  }
}
