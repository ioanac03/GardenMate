import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span class="spinner" [style.width.px]="size" [style.height.px]="size" aria-hidden="true"></span>
  `,
  styleUrls: ['./loading-spinner.scss']
})
export class LoadingSpinnerComponent {
  @Input() size: number = 20; // Poți schimba dimensiunea din exterior dacă ai nevoie
}