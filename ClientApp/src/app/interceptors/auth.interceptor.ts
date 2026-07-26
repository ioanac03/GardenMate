import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError, Observable, shareReplay ,tap} from 'rxjs';
import { AuthResponseModel } from '../../models/auth-response.interface';

// Refresh call partajat între toate request-urile care primesc 401 în același timp.
let refreshInProgress$: Observable<AuthResponseModel> | null = null;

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
        // Dacă un refresh e deja în desfășurare, ne "agățăm" de el în loc să pornim unul nou.
        if (!refreshInProgress$) {
          refreshInProgress$ = authService.refreshToken().pipe(
            tap(() => (refreshInProgress$ = null)),
            catchError((refreshError) => {
              refreshInProgress$ = null;
              authService.clearToken();
              router.navigate(['/landing']);
              return throwError(() => refreshError);
            }),
            shareReplay(1)
          );
        }

        return refreshInProgress$.pipe(
          switchMap((response) => {
            const retryReq = req.clone({
              setHeaders: { Authorization: `Bearer ${response.accessToken}` },
            });
            return next(retryReq);
          })
        );
      }
      return throwError(() => error);
    })
  );
};



