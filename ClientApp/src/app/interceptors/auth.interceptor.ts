import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError, Observable, shareReplay, tap, finalize } from 'rxjs';
import { AuthResponseModel } from '../../models/auth-response.interface';

// Refresh call partajat între toate request-urile care primesc 401 în același timp.
let refreshInProgress$: Observable<AuthResponseModel> | null = null;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  //verify the request to see if it's a login/register/refresh or logout request
  const isLoginRequest = req.url.includes('/api/Auth/login');
  const isRegisterRequest = req.url.includes('/api/Auth/register');
  const isRefreshRequest = req.url.includes('/api/Auth/refresh');
  const isLogoutRequest = req.url.includes('/api/Auth/logout');

  // verify if it is a login/register request, if so, we don't need to add the token to the request
  if (isRefreshRequest) {
    const refreshRequest = req.clone({
      withCredentials: true,
    });

    return next(refreshRequest);
  }

  // If it's a login or register request, we don't need to add the token to the request, but we do need to set withCredentials to true
  if (isLoginRequest || isRegisterRequest) {
    return next(
      req.clone({
        withCredentials: true,
      }),
    );
  }

  const token = authService.getToken();

  const authenticatedRequest = addAccessToken(req, token, isLogoutRequest);

  return next(authenticatedRequest).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401) {
        return throwError(() => error);
      }

      if (isLogoutRequest) {
        authService.clearToken();
        router.navigate(['/landing']);

        return throwError(() => error);
      }

      if (!refreshInProgress$) {
        refreshInProgress$ = authService.refreshToken().pipe(
          catchError((refreshError) => {
            authService.clearToken();
            router.navigate(['/landing']);

            return throwError(() => refreshError);
          }),
          finalize(() => {
            refreshInProgress$ = null;
          }),
          shareReplay({
            bufferSize: 1,
            refCount: false,
          }),
        );
      }

      return refreshInProgress$.pipe(
        switchMap(() => {
          const newToken = authService.getToken();

          if (!newToken) {
            return throwError(() => new Error('Refresh completed without a new access token.'));
          }

          const retryRequest = req.clone({
            setHeaders: {
              Authorization: `Bearer ${newToken}`,
            },
          });

          return next(retryRequest);
        }),
      );
    }),
  );
};

function addAccessToken(
  request: HttpRequest<unknown>,
  token: string | null,
  includeCredentials: boolean,
): HttpRequest<unknown> {
  if (!token && !includeCredentials) {
    return request;
  }

  return request.clone({
    ...(token
      ? {
          setHeaders: {
            Authorization: `Bearer ${token}`,
          },
        }
      : {}),
    withCredentials: includeCredentials,
  });
}
