import { Component, OnInit, OnDestroy, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { HeaderComponent } from '../shared/components/header/header';
import { MatIconModule } from '@angular/material/icon';
import { LoadingSpinnerComponent } from '../shared/components/loading-spinner/loading-spinner';

interface Slide {
  image: string;
}

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, HeaderComponent, LoadingSpinnerComponent],
  // imports: [CommonModule, RouterLink, HeaderComponent,MatIconModule],
  templateUrl: './landing.html',
  styleUrls: ['./landing.scss'],
})
export class LandingComponent implements OnInit, OnDestroy {
  email = '';
  password = '';
  fieldErrors: { [key: string]: string } = {};

  errorMessage: string | null = null;
  slides: Slide[] = [
    { image: 'https://images.unsplash.com/photo-1526397751294-331021109fbd?w=1200&q=80' },
    { image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1501004318641-b39e6451bec6?w=1600&q=80' },
    {
      image:
        'https://images.unsplash.com/photo-1567428051128-5f09a0200655?q=80&w=1170&auto=format&fit=crop',
    },
  ];

  currentIndex = 0;
  isAuthenticated = false;
  showPassword = false;
  isLoading = false;
  protected readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private intervalId?: ReturnType<typeof setInterval>;

  constructor(private cdr: ChangeDetectorRef) {}

  private startAutoSlide(): void {
    this.stopAutoSlide();
    this.intervalId = setInterval(() => {
      this.moveNext();
      this.cdr.detectChanges();
    }, 5000);
  }

  private stopAutoSlide(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
      this.intervalId = undefined;
    }
  }

  ngOnInit(): void {
    this.startAutoSlide();
  }

  ngOnDestroy(): void {
    this.stopAutoSlide();
  }

  private moveNext(): void {
    if (this.currentIndex < this.slides.length - 1) {
      this.currentIndex++;
    } else {
      this.currentIndex = 0;
    }
  }

  next(): void {
    this.stopAutoSlide();
    this.moveNext();
    this.startAutoSlide();
  }

  prev(): void {
    this.stopAutoSlide();
    if (this.currentIndex > 0) {
      this.currentIndex--;
    } else {
      this.currentIndex = this.slides.length - 1;
    }
    this.startAutoSlide();
  }

  goTo(index: number): void {
    this.stopAutoSlide();
    this.currentIndex = index;
    this.startAutoSlide();
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  validateEmail(): void {
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!this.email) {
      this.fieldErrors['email'] = 'Email is required.';
    } else if (!emailRegex.test(this.email)) {
      this.fieldErrors['email'] = 'Invalid email format or contains forbidden characters.';
    } else {
      delete this.fieldErrors['email'];
    }
  }

  validatePassword(): void {
    if (!this.password) {
      this.fieldErrors['password'] = 'Password is required.';
    } else {
      delete this.fieldErrors['password'];
    }
  }

  private validateForm(): boolean {
    this.validateEmail();
    this.validatePassword();
    return Object.keys(this.fieldErrors).length === 0;
  }

  onLoginSubmit(): void {
    if (!this.validateForm()) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = null;

    if (!this.validateForm()) {
      return;
    }

    const credentials = {
      email: this.email,
      password: this.password,
    };

    this.authService.login(credentials).subscribe({
      next: (response) => {
        console.log('You are logged in!', response);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.isLoading = false;
        console.error('Invalid email or password!', err);

        if (err.status === 0) {
          this.errorMessage =
            'We couldn’t connect to the server. Please try again in a few moments.';
        } else if (err.error && typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error?.errors) {
          this.errorMessage = Object.values(err.error.errors).flat().join(' ');
        } else {
          this.errorMessage =
            err.error?.message || 'The email or password you entered is incorrect.';
        }
        this.cdr.markForCheck();
      },
    });
  }
}
