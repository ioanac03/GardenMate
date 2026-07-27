import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.scss',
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
  isLoading = false;

  readonly profilePictures: ProfilePictures[] = Object.values(ProfilePictures);
  selectedProfilePicture: ProfilePictures | null = null;

  private readonly allowedDomains = ['gmail.com', 'yahoo.com', 'centric.eu'];

  private isEmailDomainAllowed(email: string): boolean {
    const parts = email.toLowerCase().split('@');
    if (parts.length !== 2) return false;
    const domain = parts[1];
    return this.allowedDomains.includes(domain);
  }

  selectProfilePicture(pic: ProfilePictures): void {
    this.selectedProfilePicture = pic;
    console.log(
      'selected:',
      this.selectedProfilePicture,
      'index:',
      this.profilePictures.indexOf(this.selectedProfilePicture!),
    );
  }

  constructor(
    private router: Router,
    private authService: AuthService,
  ) {}

  onRegister(): void {
    if (!this.email || !this.username || !this.password || !this.confirmPassword) {
      this.errorMessage = 'Please fill in every field to continue.';
      return;
    }
    if (!this.isEmailDomainAllowed(this.email)) {
      this.errorMessage = 'Email must end in @gmail.com, @yahoo.com or @centric.eu.';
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
    if (!this.selectedProfilePicture) {
      this.errorMessage = 'Please choose a profile picture.';
      return;
    }

    this.errorMessage = '';
    this.isLoading = true;

    const registerData = {
      email: this.email,
      username: this.username,
      password: this.password,
      confirmPassword: this.confirmPassword,
      profilePicture: this.profilePictures.indexOf(this.selectedProfilePicture!),
    };

    this.authService.register(registerData).subscribe({
      next: (response) => {
        this.isLoading = false;
        localStorage.setItem('profilePicture', this.selectedProfilePicture || '');
        localStorage.setItem('memberSince', new Date().toISOString());

        console.log('Înregistrare reușită!', response);
        this.router.navigate(['/welcome-page']);
      },
      error: (err) => {
        this.isLoading = false;
        console.error('Eroare la înregistrare:', err);
        if (err.error && typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.message) {
          this.errorMessage = err.error.message;
        } else {
          this.errorMessage = 'A server error occurred. Please try again.';
        }
      },
    });
  }
}
