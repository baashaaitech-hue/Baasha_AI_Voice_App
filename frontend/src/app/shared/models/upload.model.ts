export type UploadJobStatus = 'Pending' | 'Processing' | 'Completed' | 'PartialSuccess' | 'Failed';

export interface ContactUpload {
  id: string;
  fileName: string;
  totalRows: number;
  processedRows: number;
  failedRows: number;
  status: UploadJobStatus;
  createdAt: string;
}

export interface ParseProgress {
  jobId: string;
  percent: number;
  processed: number;
  total: number;
  errors: string[];
  status: UploadJobStatus;
}

export interface DashboardStats {
  totalLeads: number;
  totalUploads: number;
  processingUploads: number;
  failedLeads: number;
  recentUploads: ContactUpload[];
}

export interface PlanSummaryItem {
  planId: string;
  planName: string;
  tenantCount: number;
}

export interface SuperAdminStats {
  totalTenants: number;
  activeTenants: number;
  inactiveTenants: number;
  systemWideLeads: number;
  systemWideUploads: number;
  planBreakdown: PlanSummaryItem[];
}
