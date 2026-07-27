import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../../services/auth.service";
import { inject } from "@angular/core";

export const adminGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAdmin()) {
    return true;
  }

  // Redirect to login and preserve the original URL so we could resume after login.
  return router.createUrlTree(['/dashboard']);
};