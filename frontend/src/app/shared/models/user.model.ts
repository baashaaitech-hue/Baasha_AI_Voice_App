export interface TenantUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  role: string;
  isActive: boolean;
  lastLoginAt: string | null;
  createdAt: string;
}

export interface CreateUserRequest {
  email: string;
  firstName: string;
  lastName: string;
  role: 'ClientAdmin' | 'User';
  tenantId: string;
}

export interface CreateUserResponse {
  user: TenantUser;
  temporaryPassword: string;
}
