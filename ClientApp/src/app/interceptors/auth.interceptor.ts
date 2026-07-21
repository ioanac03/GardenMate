<<<<<<< HEAD
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
=======
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
>>>>>>> Teodor

// Functional HTTP interceptor that runs before every outgoing request.
// It reads the stored JWT from AuthService and adds it to the Authorization header
// so protected API endpoints (e.g. [Authorize] or [Authorize(Roles = "Admin")]) accept the request.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
<<<<<<< HEAD
  const token = inject(AuthService).getToken();

  // Only attach the header when a token exists.
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    return next(cloned);
  }

  // No token — forward the original request unchanged (e.g. login/register).
  return next(req);
=======
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

if (req.url.endsWith('/api/Auth/logout')) {
    return next(req).pipe(
      catchError((err) => {
        authService.clearToken();
        router.navigate(['/login']);
        return throwError(() => err);
      })
    );
  }

  let clonedReq = req;
  if (token) {
    clonedReq = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }
  return next(clonedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        

        return authService.refreshToken().pipe(
          switchMap((response) => {
  
            const retryReq = req.clone({
              setHeaders: { Authorization: `Bearer ${response.accessToken}` },
              withCredentials: true
            });
            return next(retryReq);
          }),
          catchError((refreshError) => {
            authService.clearToken();
            router.navigate(['/login']);
            return throwError(() => refreshError);
          })
        );
      }
      return throwError(() => error);
    })
  );
>>>>>>> Teodor
};
