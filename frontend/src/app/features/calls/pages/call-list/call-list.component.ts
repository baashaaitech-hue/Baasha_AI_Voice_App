import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-call-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="page-placeholder">
      <h2>Calls</h2>
      <p>Coming in M4 — Active calls, queue status, and Exotel integration.</p>
    </div>
  `,
  styles: [`.page-placeholder { padding: 40px; color: #fff; p { color: rgba(255,255,255,0.5); } }`],
})
export class CallListComponent {}
