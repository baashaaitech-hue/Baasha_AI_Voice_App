import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { superAdminGuard } from './core/guards/super-admin.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  // Auth routes (no layout wrapper)
  {
    path: 'auth',
    loadComponent: () => import('./layouts/auth-layout/auth-layout.component').then(m => m.AuthLayoutComponent),
    children: [
      {
        path: '',
        loadComponent: () => import('./features/auth/pages/login/login.component').then(m => m.LoginComponent),
      },
    ],
  },

  // Protected routes (admin layout with sidebar)
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layouts/admin-layout/admin-layout.component').then(m => m.AdminLayoutComponent),
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard/pages/home/home.component').then(m => m.HomeComponent),
      },
      {
        path: 'admin/clients',
        canActivate: [superAdminGuard],
        loadComponent: () => import('./features/super-admin/pages/clients/clients.component').then(m => m.ClientsComponent),
      },
      {
        path: 'admin/plans',
        canActivate: [superAdminGuard],
        loadComponent: () => import('./features/super-admin/pages/plans/plans.component').then(m => m.PlansComponent),
      },
      {
        path: 'calls',
        loadComponent: () => import('./features/calls/pages/call-list/call-list.component').then(m => m.CallListComponent),
      },
      {
        path: 'leads',
        loadComponent: () => import('./features/leads/pages/lead-list/lead-list.component').then(m => m.LeadListComponent),
      },
      {
        path: 'upload',
        loadComponent: () => import('./features/upload/pages/upload/upload.component').then(m => m.UploadComponent),
      },
      {
        path: 'admin/users',
        loadComponent: () => import('./features/users/pages/users/users.component').then(m => m.UsersComponent),
      },
      {
        path: 'users',
        loadComponent: () => import('./features/users/pages/users/users.component').then(m => m.UsersComponent),
      },
      {
        path: 'scripts',
        loadComponent: () => import('./features/script-builder/pages/script-builder/script-builder.component').then(m => m.ScriptBuilderComponent),
      },
      {
        path: 'knowledge-base',
        loadComponent: () => import('./features/knowledge-base/pages/knowledge-base/knowledge-base.component').then(m => m.KnowledgeBaseComponent),
      },
    ],
  },

  { path: '**', redirectTo: 'dashboard' },
];
