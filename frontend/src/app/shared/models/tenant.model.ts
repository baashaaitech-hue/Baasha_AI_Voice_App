export interface Tenant {
  id: string;
  name: string;
  slug: string;
  contactEmail: string;
  contactPhone: string;
  logoUrl: string | null;
  planId: string;
  planName: string;
  planPrice: number;
  defaultLanguage: string;
  supportedLanguages: string[];
  concurrencyLimit: number;
  isActive: boolean;
  trialEndsAt: string | null;
  userCount: number;
  createdAt: string;
}

export interface CreateTenantRequest {
  name: string;
  contactEmail: string;
  contactPhone: string;
  planId: string;
  defaultLanguage: string;
  supportedLanguages: string[];
  concurrencyLimit: number;
  adminFirstName: string;
  adminLastName: string;
  trialEndsAt?: string | null;
  logoUrl?: string | null;
}

export interface CreateTenantResponse {
  tenant: Tenant;
  adminEmail: string;
  adminTemporaryPassword: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
