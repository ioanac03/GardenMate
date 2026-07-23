import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-welcome-page',
  standalone: true,
  imports: [],
  templateUrl: './welcome-page.html',
  styleUrl: './welcome-page.scss'
})
export class WelcomeComponent {

  constructor(private router: Router) {}

  goToAddPlant(): void {
    this.router.navigate(['/my-account'], { queryParams: { openModal: 'addPlant' } });
  }
  goToDashboard(): void {
  this.router.navigate(['/dashboard']);
}
}