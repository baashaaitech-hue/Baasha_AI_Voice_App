import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormArray, FormGroup } from '@angular/forms';
import { ScriptService } from '../../../../core/services/script.service';
import { Script, CreateScriptRequest, UpdateScriptRequest } from '../../../../shared/models/script.model';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-script-builder',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './script-builder.component.html',
  styleUrls: ['./script-builder.component.scss'],
})
export class ScriptBuilderComponent implements OnInit {
  private scriptSvc = inject(ScriptService);
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);

  scripts = signal<Script[]>([]);
  isLoading = signal(true);
  showEditor = signal(false);
  isSubmitting = signal(false);
  editingScript = signal<Script | null>(null);
  escalationInput = signal('');

  scriptForm = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    introText: ['', [Validators.required, Validators.maxLength(2000)]],
    faqs: this.fb.array([]),
    escalationPhrases: [[] as string[]],
  });

  get faqs(): FormArray { return this.scriptForm.get('faqs') as FormArray; }

  ngOnInit() {
    this.loadScripts();
  }

  loadScripts() {
    this.isLoading.set(true);
    this.scriptSvc.getScripts().subscribe({
      next: scripts => { this.scripts.set(scripts); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  openCreate() {
    this.editingScript.set(null);
    this.scriptForm.reset({ name: '', introText: '', escalationPhrases: [] });
    while (this.faqs.length) this.faqs.removeAt(0);
    this.addFaq();
    this.escalationInput.set('');
    this.showEditor.set(true);
  }

  openEdit(script: Script) {
    this.editingScript.set(script);
    this.scriptForm.patchValue({
      name: script.name,
      introText: script.introText,
      escalationPhrases: [...script.escalationPhrases],
    });
    while (this.faqs.length) this.faqs.removeAt(0);
    script.faqs.forEach(f => this.faqs.push(this.createFaqGroup(f.question, f.answer)));
    if (this.faqs.length === 0) this.addFaq();
    this.escalationInput.set('');
    this.showEditor.set(true);
  }

  closeEditor() {
    this.showEditor.set(false);
    this.editingScript.set(null);
  }

  createFaqGroup(question = '', answer = ''): FormGroup {
    return this.fb.group({
      question: [question, Validators.required],
      answer: [answer, Validators.required],
    });
  }

  addFaq() { this.faqs.push(this.createFaqGroup()); }

  removeFaq(i: number) { if (this.faqs.length > 1) this.faqs.removeAt(i); }

  addEscalation() {
    const val = this.escalationInput().trim();
    if (!val) return;
    const current: string[] = this.scriptForm.get('escalationPhrases')?.value ?? [];
    if (!current.includes(val)) this.scriptForm.patchValue({ escalationPhrases: [...current, val] });
    this.escalationInput.set('');
  }

  removeEscalation(phrase: string) {
    const current: string[] = this.scriptForm.get('escalationPhrases')?.value ?? [];
    this.scriptForm.patchValue({ escalationPhrases: current.filter(p => p !== phrase) });
  }

  onEscalationKeydown(e: KeyboardEvent) {
    if (e.key === 'Enter') { e.preventDefault(); this.addEscalation(); }
  }

  onSubmit() {
    if (this.scriptForm.invalid) return;
    this.isSubmitting.set(true);
    const val = this.scriptForm.value;
    const faqs = (val.faqs as any[]).map(f => ({ question: f.question, answer: f.answer }));

    const editing = this.editingScript();
    if (editing) {
      const req: UpdateScriptRequest = {
        name: val.name!, introText: val.introText!,
        faqs, escalationPhrases: val.escalationPhrases ?? [],
      };
      this.scriptSvc.updateScript(editing.id, req).subscribe({
        next: () => { this.isSubmitting.set(false); this.closeEditor(); this.loadScripts(); },
        error: () => this.isSubmitting.set(false),
      });
    } else {
      const req: CreateScriptRequest = {
        name: val.name!, introText: val.introText!,
        faqs, escalationPhrases: val.escalationPhrases ?? [],
      };
      this.scriptSvc.createScript(req).subscribe({
        next: () => { this.isSubmitting.set(false); this.closeEditor(); this.loadScripts(); },
        error: () => this.isSubmitting.set(false),
      });
    }
  }

  deleteScript(script: Script) {
    if (!confirm(`Delete script "${script.name}"?`)) return;
    this.scriptSvc.deleteScript(script.id).subscribe(() => this.loadScripts());
  }
}
