import {
  Component, OnDestroy, inject, signal, computed, ElementRef, ViewChild
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { UploadService } from '../../../../core/services/upload.service';
import { SignalRService } from '../../../../core/services/signalr.service';
import { ParseProgress, UploadJobStatus } from '../../../../shared/models/upload.model';

type UploadState = 'idle' | 'validating' | 'uploading' | 'processing' | 'done' | 'error';

@Component({
  selector: 'app-upload',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss'],
})
export class UploadComponent implements OnDestroy {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  private uploadService = inject(UploadService);
  private signalR = inject(SignalRService);
  downloadingTemplate = signal(false);
  private progressSub?: Subscription;

  state = signal<UploadState>('idle');
  dragOver = signal(false);
  selectedFile = signal<File | null>(null);
  language = signal('en');
  progress = signal<ParseProgress | null>(null);
  errorMsg = signal<string | null>(null);
  jobId = signal<string | null>(null);

  readonly languages = [
    { code: 'en', label: 'English' },
    { code: 'ta', label: 'Tamil' },
    { code: 'hi', label: 'Hindi' },
    { code: 'ml', label: 'Malayalam' },
    { code: 'te', label: 'Telugu' },
  ];

  readonly isProcessing = computed(() =>
    this.state() === 'uploading' || this.state() === 'processing'
  );

  readonly progressPercent = computed(() => this.progress()?.percent ?? 0);
  readonly progressStatus = computed(() => this.progress()?.status ?? 'Pending');

  onDragOver(e: DragEvent): void {
    e.preventDefault();
    this.dragOver.set(true);
  }

  onDragLeave(): void { this.dragOver.set(false); }

  onDrop(e: DragEvent): void {
    e.preventDefault();
    this.dragOver.set(false);
    const file = e.dataTransfer?.files?.[0];
    if (file) this.selectFile(file);
  }

  onFileSelected(e: Event): void {
    const file = (e.target as HTMLInputElement).files?.[0];
    if (file) this.selectFile(file);
  }

  openFilePicker(): void { this.fileInput.nativeElement.click(); }

  private selectFile(file: File): void {
    this.errorMsg.set(null);
    if (!file.name.endsWith('.xlsx')) {
      this.errorMsg.set('Only .xlsx files are supported.');
      return;
    }
    if (file.size > 10 * 1024 * 1024) {
      this.errorMsg.set('File must be under 10 MB.');
      return;
    }
    this.selectedFile.set(file);
    this.state.set('validating');
    // Brief validation state before showing ready
    setTimeout(() => { if (this.state() === 'validating') this.state.set('idle'); }, 600);
  }

  async upload(): Promise<void> {
    const file = this.selectedFile();
    if (!file) return;

    this.state.set('uploading');
    this.errorMsg.set(null);
    this.progress.set(null);

    this.uploadService.uploadFile(file, this.language()).subscribe({
      next: async ({ jobId }) => {
        this.jobId.set(jobId);
        this.state.set('processing');
        await this.subscribeToProgress(jobId);
      },
      error: err => {
        this.state.set('error');
        this.errorMsg.set(err.error?.message ?? 'Upload failed. Please try again.');
      },
    });
  }

  private async subscribeToProgress(jobId: string): Promise<void> {
    try {
      await this.signalR.connect();
      await this.signalR.joinJob(jobId);

      this.progressSub = this.signalR.parseProgress.subscribe(data => {
        if (data.jobId !== jobId) return;
        this.progress.set(data);

        if (data.status === 'Completed' || data.status === 'PartialSuccess') {
          this.state.set('done');
          this.signalR.leaveJob(jobId);
        } else if (data.status === 'Failed') {
          this.state.set('error');
          this.errorMsg.set(data.errors[0] ?? 'Processing failed.');
          this.signalR.leaveJob(jobId);
        }
      });
    } catch {
      this.state.set('error');
      this.errorMsg.set('Could not connect for real-time updates. Refresh to check status.');
    }
  }

  reset(): void {
    this.progressSub?.unsubscribe();
    this.state.set('idle');
    this.selectedFile.set(null);
    this.progress.set(null);
    this.errorMsg.set(null);
    this.jobId.set(null);
    if (this.fileInput) this.fileInput.nativeElement.value = '';
  }

  formatBytes(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
  }

  downloadTemplate(): void {
    this.downloadingTemplate.set(true);
    this.uploadService.downloadTemplate().subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'contacts_template.xlsx';
        a.click();
        URL.revokeObjectURL(url);
        this.downloadingTemplate.set(false);
      },
      error: () => this.downloadingTemplate.set(false),
    });
  }

  ngOnDestroy(): void {
    this.progressSub?.unsubscribe();
    const jid = this.jobId();
    if (jid) this.signalR.leaveJob(jid);
  }
}
