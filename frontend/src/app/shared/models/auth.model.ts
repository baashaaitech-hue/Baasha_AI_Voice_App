export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: AuthUser;
}

export interface AuthUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  role: 'SuperAdmin' | 'ClientAdmin' | 'User';
  tenantId: string | null;
  tenantName: string | null;
  permissions: string[];
}
