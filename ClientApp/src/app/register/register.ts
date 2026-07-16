import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {
  email = '';
  username = '';
  password = '';
  confirmPassword = '';
  subscribeNews = false;
  showPassword = false;
  showConfirm = false;
  errorMessage = '';

  constructor(private router: Router) {}

  onRegister(): void {
    if (!this.email || !this.username || !this.password || !this.confirmPassword) {
      this.errorMessage = 'Please fill in every field to continue.';
      return;
    }
    if (this.password.length < 8) {
      this.errorMessage = 'Password must be at least 8 characters.';
      return;
    }
    if (this.password !== this.confirmPassword) {
      this.errorMessage = 'Passwords do not match.';
      return;
    }
    this.errorMessage = '';

    // TODO: cand ai backend-ul conectat, pune aici POST /api/register
    // si redirectioneaza catre dashboard doar daca raspunsul e ok (2xx).
    // Momentan redirectioneaza direct:
    this.router.navigate(['/dashboard']);
  }
}