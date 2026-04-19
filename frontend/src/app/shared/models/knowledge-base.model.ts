export type KBDocumentStatus = 'Processing' | 'Indexed' | 'Failed';

export interface KnowledgeDocument {
  id: string;
  fileName: string;
  fileType: string;
  fileSizeBytes: number;
  status: KBDocumentStatus;
  chunkCount: number;
  errorMessage: string | null;
  createdAt: string;
}
