export interface Plan {
  id: string;
  name: string;
  description: string;
  pricePerMonth: number;
  maxConcurrentCalls: number;
  maxLeadsPerMonth: number;
  maxUsers: number;
  features: string[];
  isActive: boolean;
  sortOrder: number;
  includesRAG: boolean;
  maxKBDocuments: number;
  maxScriptVersions: number;
}

export interface CreatePlanRequest {
  name: string;
  description: string;
  pricePerMonth: number;
  maxConcurrentCalls: number;
  maxLeadsPerMonth: number;
  maxUsers: number;
  features: string[];
  sortOrder: number;
  includesRAG: boolean;
  maxKBDocuments: number;
  maxScriptVersions: number;
}

export interface UpdatePlanRequest {
  name: string;
  description: string;
  pricePerMonth: number;
  maxConcurrentCalls: number;
  maxLeadsPerMonth: number;
  maxUsers: number;
  features: string[];
  includesRAG: boolean;
  maxKBDocuments: number;
  maxScriptVersions: number;
}
