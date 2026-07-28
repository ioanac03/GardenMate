import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';
import { RegisterRequestModel } from '../../models/register-request.interface';
import { LoadingSpinnerComponent } from '../shared/components/loading-spinner/loading-spinner';
import { UsersService } from '../../services/users.service';
@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LoadingSpinnerComponent],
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

  fieldErrors: { [key: string]: string } = {};

  profilePictures: string[] = [
    '/profile-pictures/1.png',
    '/profile-pictures/2.png',
    '/profile-pictures/3.png',
    '/profile-pictures/4.png',
    '/profile-pictures/5.png',
  ];
  selectedProfilePicture: string | null = null;
  private readonly pictureEnumNames = ['Poza1', 'Poza2', 'Poza3', 'Poza4', 'Poza5'];

  constructor(
    private router: Router,
    private authService: AuthService,
    private usersService: UsersService,
  ) {}

  selectProfilePicture(pic: string): void {
    this.selectedProfilePicture = pic;
    delete this.fieldErrors['profilePicture'];
  }

  validateEmail(): void {
    delete this.fieldErrors['email'];

    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    if (!this.email) {
      this.fieldErrors['email'] = 'Email is required.';
    } else if (!emailRegex.test(this.email)) {
      this.fieldErrors['email'] = 'Invalid email format or contains forbidden characters.';
    } else {
      // Verificare unicitate email din lista de utilizatori
      this.usersService.getAllUsers().subscribe({
        next: (users: any[]) => {
          const emailExists = users.some(
            (u) => u.email?.toLowerCase() === this.email.toLowerCase(),
          );
          if (emailExists) {
            this.fieldErrors['email'] = 'This email is already in use.';
          }
        },
        error: (err) => {
          console.error('Could not verify email uniqueness', err);
        },
      });
    }
  }

  validateUsername(): void {
    delete this.fieldErrors['username'];

    if (!this.username) {
      this.fieldErrors['username'] = 'Username is required.';
    } else if (this.username.length > 30) {
      this.fieldErrors['username'] = 'Username cannot exceed 30 characters.';
    } else if (!/^[a-zA-Z0-9_ -]+$/.test(this.username)) {
      this.fieldErrors['username'] =
        'Username can only contain letters, numbers, spaces, underscore and dash.';
    } else {
      // Verificare unicitate username din lista de utilizatori
      this.usersService.getAllUsers().subscribe({
        next: (users: any[]) => {
          const userExists = users.some(
            (u) => u.username?.toLowerCase() === this.username.toLowerCase(),
          );
          if (userExists) {
            this.fieldErrors['username'] = 'This username is already taken.';
          }
        },
        error: (err) => {
          console.error('Could not verify username uniqueness', err);
        },
      });
    }
  }

  validatePassword(): void {
    if (!this.password) {
      this.fieldErrors['password'] = 'Password is required.';
    } else if (this.password.length < 8) {
      this.fieldErrors['password'] = 'Password must have at least 8 characters.';
    } else if (!/^[a-zA-Z0-9_ -]+$/.test(this.password)) {
      this.fieldErrors['password'] =
        'Password can only contain letters, numbers, spaces, underscore and dash.';
    } else {
      delete this.fieldErrors['password'];
    }

    if (this.confirmPassword) {
      this.validateConfirmPassword();
    }
  }

  validateConfirmPassword(): void {
    if (!this.confirmPassword) {
      this.fieldErrors['confirmPassword'] = 'Confirm password is required.';
    } else if (this.password && this.confirmPassword !== this.password) {
      this.fieldErrors['confirmPassword'] = 'Passwords do not match.';
    } else if (this.password && !/^[a-zA-Z0-9_ -]+$/.test(this.confirmPassword)) {
      this.fieldErrors['confirmPassword'] =
        'Confirm password can only contain letters, numbers, spaces, underscore and dash.';
    } else {
      delete this.fieldErrors['confirmPassword'];
    }
  }

  private validateForm(): boolean {
    this.validateEmail();
    this.validateUsername();
    this.validatePassword();
    this.validateConfirmPassword();

    if (!this.selectedProfilePicture) {
      this.fieldErrors['profilePicture'] = 'Please choose a profile picture.';
    }

    return Object.keys(this.fieldErrors).length === 0;
  }

  onRegister(): void {
    this.errorMessage = '';

    const hasErrors = Object.keys(this.fieldErrors).some(
      (key) => this.fieldErrors[key] !== null && this.fieldErrors[key] !== '',
    );

    if (!this.validateForm()) {
      return;
    }

    if (hasErrors) {
      console.log('Formularul conține erori. Corectează-le înainte de a continua.');
      return;
    }

    this.isLoading = true;

    // In backend va ajunge "Poza4" nu calea de la poza4, altfel da eroare
    const pictureIndex = this.profilePictures.indexOf(this.selectedProfilePicture!);
    const pictureEnumValue = this.pictureEnumNames[pictureIndex];

    const registerData: RegisterRequestModel = {
      email: this.email,
      username: this.username,
      password: this.password,
      profilePicture: pictureEnumValue as ProfilePictures,
      confirmPassword: this.confirmPassword,
    };

    this.authService.register(registerData).subscribe({
      next: (response) => {
        this.isLoading = false;
        localStorage.setItem('profilePicture', this.selectedProfilePicture!);
        localStorage.setItem('memberSince', new Date().toISOString());

        console.log('Înregistrare reușită!', response);
        this.router.navigate(['/welcome-page']);
      },
      error: (err) => {
        this.isLoading = false;
        const errorMsg = err.error?.message || err.error || '';
        const errorString = typeof errorMsg === 'string' ? errorMsg.toLowerCase() : '';

        if (errorString.includes('username') || errorString.includes('already taken')) {
          this.fieldErrors['username'] = 'This username is already taken.';
        } else if (errorString.includes('email') || errorString.includes('already in use')) {
          this.fieldErrors['email'] = 'This email is already in use.';
        } else if (err.error && typeof err.error === 'string') {
          this.errorMessage = err.error;
        } else if (err.error && err.error.errors) {
          const errors = err.error.errors;
          if (errors['Username'] || errors['username']) {
            this.fieldErrors['username'] = 'This username is already taken.';
          }
          if (errors['Email'] || errors['email']) {
            this.fieldErrors['email'] = 'This email is already in use.';
          }
          if (!errors['Username'] && !errors['username'] && !errors['Email'] && !errors['email']) {
            this.errorMessage = Object.values(errors).flat().join(' ');
          }
        } else {
          this.errorMessage = 'A server error occurred. Please try again.';
        }
      },
    });
  }
}
