import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';

// Functional HTTP interceptor that runs before every outgoing request.
// It reads the stored JWT from AuthService and adds it to the Authorization header
// so protected API endpoints (e.g. [Authorize] or [Authorize(Roles = "Admin")]) accept the request.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  const isAuthEndpoint = 
    req.url.endsWith('/api/Auth/login') || 
    req.url.endsWith('/api/Auth/register') || 
    req.url.endsWith('/api/Auth/logout') || 
    req.url.endsWith('/api/Auth/refresh');

  if (isAuthEndpoint) {
    let clonedReq = req;
    if (token) {
      clonedReq = req.clone({
        setHeaders: { Authorization: `Bearer ${token}` },
        withCredentials: true,
      });
    }

    return next(clonedReq).pipe(
      catchError((err) => {
        if (req.url.endsWith('/api/Auth/logout') || req.url.endsWith('/api/Auth/refresh')) {
          authService.clearToken();
          router.navigate(['/landing']);
        }
        return throwError(() => err);
      })
    );
  }

  let clonedReq = req;
  if (token) {
    clonedReq = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` },
    });
  }

  return next(clonedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        return authService.refreshToken().pipe(
          switchMap((response) => {
            const retryReq = req.clone({
              setHeaders: { Authorization: `Bearer ${response.accessToken}` },
              withCredentials: true,
            });
            return next(retryReq);
          }),
          catchError((refreshError) => {
            authService.clearToken();
            router.navigate(['/landing']);
            return throwError(() => refreshError);
          })
        );
      }
      return throwError(() => error);
    })
  );
};



