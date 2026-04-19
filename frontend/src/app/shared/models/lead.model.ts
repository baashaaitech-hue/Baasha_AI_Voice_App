export type LeadStatus = 'Queued' | 'InProgress' | 'Completed' | 'Failed';

export interface Lead {
  id: string;
  name: string;
  phoneNumber: string;
  status: LeadStatus;
  language: string;
  leadScore: number | null;
  transcriptSnippet: string | null;
  calledAt: string | null;
  createdAt: string;
  uploadFileName: string;
}

export interface LeadsFilter {
  page: number;
  pageSize: number;
  status?: LeadStatus | '';
  language?: string;
  dateFrom?: string;
  dateTo?: string;
  search?: string;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
