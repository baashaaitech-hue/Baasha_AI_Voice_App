export interface FaqEntry {
  question: string;
  answer: string;
}

export interface Script {
  id: string;
  tenantId: string;
  name: string;
  introText: string;
  faqs: FaqEntry[];
  escalationPhrases: string[];
  isActive: boolean;
  version: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateScriptRequest {
  name: string;
  introText: string;
  faqs: FaqEntry[];
  escalationPhrases: string[];
}

export interface UpdateScriptRequest {
  name: string;
  introText: string;
  faqs: FaqEntry[];
  escalationPhrases: string[];
}
