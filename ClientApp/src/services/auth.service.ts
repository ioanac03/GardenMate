import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { tap } from 'rxjs';
import { AuthResponseModel } from '../app/models/auth-response.interface';
import { LoginRequestModel } from '../app/models/login-request.interface';
<<<<<<< HEAD
=======
import { RegisterRequestModel } from '../app/models';
>>>>>>> Teodor

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Base URL for the .NET AuthController endpoints.
  private readonly apiUrl = 'https://localhost:7294/api/Auth';

  // Key used to persist the JWT access token in localStorage.
  private readonly tokenKey = 'access_token';

  // Internal writable signal holding the current username (null when logged out).
  private readonly _username = signal<string | null>(this.parseUsernameFromToken());

  // Read-only view of the username exposed to the rest of the app.
  public readonly username = this._username.asReadonly();

  // Derived signal: true when a username is stored (user is logged in).
  public readonly isLoggedIn = computed(() => this._username() !== null);

  constructor(private readonly http: HttpClient) {}

  // POST /login — send credentials, store the returned token on success.
  // withCredentials: true is required so the browser accepts the refreshToken cookie
  // that the API sets in the response (Set-Cookie header).
  login(loginRequestModel: LoginRequestModel) {
<<<<<<< HEAD
    return this.http.post<AuthResponseModel>(`${this.apiUrl}/login`, { loginRequestModel}, { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.AccessToken))
=======
    return this.http.post<AuthResponseModel>(`${this.apiUrl}/login`,  loginRequestModel, { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.accessToken))
>>>>>>> Teodor
    );
  }

  // POST /register — create an account and immediately log in with the returned token.
  // withCredentials: true is needed here for the same reason as login.
<<<<<<< HEAD
  register(loginRequestModel: LoginRequestModel) {
    return this.http.post<AuthResponseModel>(`${this.apiUrl}/register`, { loginRequestModel }, { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.AccessToken))
=======
  register(registerRequestModel: RegisterRequestModel) {
    return this.http.post<AuthResponseModel>(`${this.apiUrl}/register`,  registerRequestModel , { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.accessToken))
>>>>>>> Teodor
    );
  }

  // POST /logout — tell the API to invalidate the refresh token cookie.
  // The Authorization header is added automatically by the auth interceptor.
  //the user that is connected; no need for iduser
  logout() {
    return this.http.post<void>(`${this.apiUrl}/logout`, {}, { withCredentials: true }).pipe(
      tap(() => this.clearToken())
    );
  }
<<<<<<< HEAD
=======
  
  refreshToken() {
    return this.http.post<AuthResponseModel>(`${this.apiUrl}/refresh`, {}, { withCredentials: true }).pipe(
      tap(response => {
      
        this.storeToken(response.accessToken);
      })
    );
  }
>>>>>>> Teodor

  // Returns the stored JWT or null if the user is not logged in.
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  // Store the token and update the username signal.
  private storeToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
    this._username.set(this.parseUsernameFromToken());
  }

  // Remove the token and clear the username signal.
<<<<<<< HEAD
  private clearToken(): void {
=======
  clearToken(): void {
>>>>>>> Teodor
    localStorage.removeItem(this.tokenKey);
    this._username.set(null);
  }

  // Decode the JWT payload (middle segment) and read the username claim.
  // ASP.NET Core writes ClaimTypes.Name as "unique_name" in older JWT libraries
  // and as the full URI in newer ones — so we check the most common keys.
  private parseUsernameFromToken(): string | null {
    const token = localStorage.getItem(this.tokenKey);
    if (!token) {
      return null;
    }

    try {
<<<<<<< HEAD
      const payload = JSON.parse(atob(token.split('.')[1]));
=======
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const payload = JSON.parse(atob(base64));
      
>>>>>>> Teodor

      return (
        payload['unique_name'] ??
        payload['name'] ??
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ??
<<<<<<< HEAD
        null
      );
    } catch {
      return null;
=======
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname']??
        null
      );
    } catch  {
        return null;
>>>>>>> Teodor
    }
  }

  //at the moment we do not need it
  public isUserRole(): boolean {
    const token = localStorage.getItem(this.tokenKey);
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
}
