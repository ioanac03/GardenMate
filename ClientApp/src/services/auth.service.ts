import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { tap } from 'rxjs';
import { AuthResponseModel } from '../models/auth-response.interface';
import { LoginRequestModel } from '../models/login-request.interface';
import { RegisterRequestModel } from '../models';
import { UsersService } from './users.service';
import { ProfilePictures } from '../shared/enums/profile-picture.enum';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  // Base URL for the .NET AuthController endpoints.
  private readonly apiUrl = 'https://localhost:7294/api/Auth';

  // Key used to persist the JWT access token in localStorage.
  private readonly tokenKey = 'access_token';
  private readonly profilePictureKey = 'profilePicture';

  // Internal writable signal holding the current username (null when logged out).
  private readonly _username = signal<string | null>(this.parseUsernameFromToken());

  // Read-only view of the username exposed to the rest of the app.
  public readonly username = this._username.asReadonly();

  // Derived signal: true when a username is stored (user is logged in).
  public readonly isLoggedIn = computed(() => this._username() !== null);
  private readonly _userId = signal<string | null>(this.parseUserIdFromToken());
  public readonly userId = this._userId.asReadonly();

  private readonly _profilePicture = signal<string>('/profile-pictures/1.png');
  public readonly profilePicture = this._profilePicture.asReadonly();

  constructor(
    private readonly http: HttpClient,
    private readonly usersService: UsersService,
  ) {
    if (this.getUserId()) {
      setTimeout(() => this.refreshProfilePicture());
    }
  }
  // Returns the autenticated user's username from the JWT token stored in localStorage, or null if not logged in.
  public getUsername(): string | null {
    return this._username();
  }
  //Returns the autenticated user's ID from the JWT token stored in localStorage, or null if not logged in.
  public getUserId(): string | null {
    return this._userId();
  }

  public refreshProfilePicture(): void {
    const userId = this.getUserId();
    if (!userId) return;

    this.usersService.getUserById(userId).subscribe({
      next: (user) => this._profilePicture.set(this.resolveProfilePicture(user)),
      error: () => this._profilePicture.set('/profile-pictures/1.png'),
    });
  }

  private resolveProfilePicture(profilePicture: unknown): string {
    if (profilePicture == null) {
      return '/profile-pictures/1.png';
    }

    if (typeof profilePicture === 'object') {
      if (profilePicture && 'picture' in profilePicture) {
        return this.resolveProfilePicture((profilePicture as any).picture);
      }
      if (profilePicture && 'profilePicture' in profilePicture) {
        return this.resolveProfilePicture((profilePicture as any).profilePicture);
      }
    }

    const value = String(profilePicture);
    const pictures = Object.values(ProfilePictures) as string[];

    if (/^\d+$/.test(value)) {
      const index = parseInt(value, 10);
      return pictures[index] ?? '/profile-pictures/1.png';
    }

    if (pictures.includes(value)) {
      return value;
    }

    const enumValue = (ProfilePictures as Record<string, string>)[value];
    if (enumValue) {
      return enumValue;
    }

    if (value.startsWith('/profile-pictures/')) {
      return value;
    }

    return '/profile-pictures/1.png';
  }

  public overrideUsername(newUsername: string): void {
    this._username.set(newUsername);
  }

  // POST /login — send credentials, store the returned token on success.
  // withCredentials: true is required so the browser accepts the refreshToken cookie
  // that the API sets in the response (Set-Cookie header).
  // corect
  login(loginRequestModel: LoginRequestModel) {
    return this.http
      .post<AuthResponseModel>(`${this.apiUrl}/login`, loginRequestModel, { withCredentials: true })
      .pipe(tap((response) => this.storeToken(response.accessToken)));
  }

  // POST /register — create an account and immediately log in with the returned token.
  // withCredentials: true is needed here for the same reason as login.
  // corect
  register(registerRequestModel: RegisterRequestModel) {
    return this.http
      .post<AuthResponseModel>(`${this.apiUrl}/register`, registerRequestModel, {
        withCredentials: true,
      })
      .pipe(tap((response) => this.storeToken(response.accessToken)));
  }

  // POST /logout — tell the API to invalidate the refresh token cookie.
  // The Authorization header is added automatically by the auth interceptor.
  //the user that is connected; no need for iduser
  logout() {
    return this.http
      .post<void>(`${this.apiUrl}/logout`, {}, { withCredentials: true })
      .pipe(tap(() => this.clearToken()));
  }

  refreshToken() {
    return this.http
      .post<AuthResponseModel>(`${this.apiUrl}/refresh`, {}, { withCredentials: true })
      .pipe(
        tap((response) => {
          this.storeToken(response.accessToken);
        }),
      );
  }

  // Returns the stored JWT or null if the user is not logged in.
  getToken(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  // Store the token and update the username signal.
  private storeToken(token: string): void {
    sessionStorage.setItem(this.tokenKey, token);
    this._username.set(this.parseUsernameFromToken());
    this._userId.set(this.parseUserIdFromToken());
    this.refreshProfilePicture();
  }

  // Remove the token and clear the username signal.
  clearToken(): void {
    sessionStorage.removeItem(this.tokenKey);
    this._profilePicture.set('/profile-pictures/1.png');
    this._username.set(null);
    this._userId.set(null);
  }

  // Decode the JWT payload (middle segment) and read the username claim.
  // ASP.NET Core writes ClaimTypes.Name as "unique_name" in older JWT libraries
  // and as the full URI in newer ones — so we check the most common keys.
  private parseUsernameFromToken(): string | null {
    const token = sessionStorage.getItem(this.tokenKey);
    if (!token) {
      return null;
    }

    try {
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const payload = JSON.parse(atob(base64));

      return (
        payload['unique_name'] ??
        payload['name'] ??
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname'] ??
        null
      );
    } catch {
      return null;
    }
  }
  // Decode the JWT payload (middle segment) and read the user ID claim.
  private parseUserIdFromToken(): string | null {
    const token = sessionStorage.getItem(this.tokenKey);
    if (!token) {
      return null;
    }

    try {
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const payload = JSON.parse(atob(base64));

      return (
        payload['nameid'] ??
        payload['sub'] ??
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ??
        null
      );
    } catch {
      return null;
    }
  }

  //at the moment we do not need it
  public isUserRole(): boolean {
    const token = sessionStorage.getItem(this.tokenKey);
    if (!token) {
      return false;
    }

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));

      const tokenRole: string | null =
        payload['role'] ??
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
        null;

      return tokenRole === 'user';
    } catch {
      return false;
    }
  }

  public isAdmin(): boolean {
    return this.getUsername() === 'admin';
  }
}
