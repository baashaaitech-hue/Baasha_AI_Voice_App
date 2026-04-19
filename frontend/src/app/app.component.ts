import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

// Root component — equivalent to the component declared in AppModule
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `<router-outlet />`,
  styles: [],
})
export class AppComponent {}
