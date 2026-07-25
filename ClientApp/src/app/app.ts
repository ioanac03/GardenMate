import { Component } from '@angular/core';
import{RouterOutlet} from '@angular/router';
import { WateringToastsComponent } from './shared/components/watering-toasts/watering-toasts';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    WateringToastsComponent,
  ],
 template: `
    <router-outlet></router-outlet>
    <app-watering-toasts></app-watering-toasts>
  `,
})
export class App {}