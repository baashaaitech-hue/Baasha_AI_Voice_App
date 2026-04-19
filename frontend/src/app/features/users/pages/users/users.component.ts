import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { UserService } from '../../../../core/services/user.service';
import { PlanService } from '../../../../core/services/plan.service';
import { AuthService } from '../../../../core/services/auth.service';
import { TenantService } from '../../../../core/services/tenant.service';
import { TenantUser, CreateUserRequest, CreateUserResponse } from '../../../../shared/models/user.model';
import { Tenant } from '../../../../shared/models/tenant.model';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.scss'],
})
export class UsersComponent implements OnInit {
  private userSvc = inject(UserService);
  private tenantSvc = inject(TenantService);
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);

  readonly isSuperAdmin = this.auth.isSuperAdmin;
  readonly currentUser = this.auth.currentUser;

  users = signal<TenantUser[]>([]);
  tenants = signal<Tenant[]>([]);
  selectedTenantId = signal<string>('');
  isLoading = signal(false);
  showModal = signal(false);
  isSubmitting = signal(false);
  createdResult = signal<CreateUserResponse | null>(null);

  userForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    role: ['User' as 'ClientAdmin' | 'User', Validators.required],
    tenantId: ['', Validators.required],
  });

  ngOnInit() {
    if (this.isSuperAdmin()) {
      this.tenantSvc.getAll(1, 100).subscribe(res => {
        this.tenants.set(res.items);
        if (res.items.length > 0) {
          this.selectedTenantId.set(res.items[0].id);
          this.loadUsers();
        }
      });
    } else {
      const tid = this.currentUser()?.tenantId;
      if (tid) {
        this.selectedTenantId.set(tid);
        this.loadUsers();
      }
    }
  }

  loadUsers() {
    const tid = this.selectedTenantId();
    if (!tid) return;
    this.isLoading.set(true);
    this.userSvc.getUsers(tid).subscribe({
      next: users => { this.users.set(users); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  onTenantChange(event: Event) {
    this.selectedTenantId.set((event.target as HTMLSelectElement).value);
    this.loadUsers();
  }

  openModal() {
    this.userForm.reset({ role: 'User', tenantId: this.selectedTenantId() });
    this.createdResult.set(null);
    this.showModal.set(true);
  }

  closeModal() {
    this.showModal.set(false);
    this.createdResult.set(null);
  }

  onSubmit() {
    if (this.userForm.invalid) return;
    this.isSubmitting.set(true);
    const val = this.userForm.value;
    const req: CreateUserRequest = {
      email: val.email!,
      firstName: val.firstName!,
      lastName: val.lastName!,
      role: val.role! as 'ClientAdmin' | 'User',
      tenantId: val.tenantId!,
    };
    this.userSvc.createUser(req).subscribe({
      next: res => {
        this.createdResult.set(res);
        this.isSubmitting.set(false);
        this.loadUsers();
      },
      error: () => this.isSubmitting.set(false),
    });
  }

  deleteUser(user: TenantUser) {
    if (!confirm(`Delete ${user.fullName}? This action cannot be undone.`)) return;
    this.userSvc.deleteUser(user.id).subscribe(() => this.loadUsers());
  }
}
