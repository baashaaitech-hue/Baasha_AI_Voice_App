import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { KnowledgeBaseService } from '../../../../core/services/knowledge-base.service';
import { AuthService } from '../../../../core/services/auth.service';
import { KnowledgeDocument } from '../../../../shared/models/knowledge-base.model';

@Component({
  selector: 'app-knowledge-base',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './knowledge-base.component.html',
  styleUrls: ['./knowledge-base.component.scss'],
})
export class KnowledgeBaseComponent implements OnInit {
  private kbSvc = inject(KnowledgeBaseService);
  private auth = inject(AuthService);

  documents = signal<KnowledgeDocument[]>([]);
  isLoading = signal(true);
  isUploading = signal(false);
  dragOver = signal(false);
  errorMsg = signal<string | null>(null);

  readonly currentUser = this.auth.currentUser;

  ngOnInit() {
    this.loadDocuments();
  }

  loadDocuments() {
    this.isLoading.set(true);
    this.kbSvc.getDocuments().subscribe({
      next: docs => { this.documents.set(docs); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  onDragOver(e: DragEvent) { e.preventDefault(); this.dragOver.set(true); }
  onDragLeave() { this.dragOver.set(false); }

  onDrop(e: DragEvent) {
    e.preventDefault();
    this.dragOver.set(false);
    const file = e.dataTransfer?.files?.[0];
    if (file) this.uploadFile(file);
  }

  onFileSelected(e: Event) {
    const file = (e.target as HTMLInputElement).files?.[0];
    if (file) this.uploadFile(file);
    (e.target as HTMLInputElement).value = '';
  }

  uploadFile(file: File) {
    const allowed = ['.pdf', '.txt', '.docx'];
    const ext = '.' + file.name.split('.').pop()?.toLowerCase();
    if (!allowed.includes(ext)) {
      this.errorMsg.set('Only PDF, TXT, and DOCX files are supported.');
      return;
    }
    this.errorMsg.set(null);
    this.isUploading.set(true);
    this.kbSvc.uploadDocument(file).subscribe({
      next: () => {
        this.isUploading.set(false);
        this.loadDocuments();
      },
      error: err => {
        this.isUploading.set(false);
        this.errorMsg.set(err.error?.message ?? 'Upload failed. Check your plan includes Knowledge Base.');
      },
    });
  }

  deleteDocument(doc: KnowledgeDocument) {
    if (!confirm(`Delete "${doc.fileName}"?`)) return;
    this.kbSvc.deleteDocument(doc.id).subscribe(() => this.loadDocuments());
  }

  formatBytes(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
  }

  statusColor(status: string): string {
    const map: Record<string, string> = { Indexed: 'success', Processing: 'info', Failed: 'error' };
    return map[status] ?? 'secondary';
  }
}
