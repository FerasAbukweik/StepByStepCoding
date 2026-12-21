import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { AuthService } from '../services/data/auth-service';

export const authGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.me({ silent: state.url === '/' }).pipe(
    map(() => true),
    catchError(() =>
      of(
        state.url === '/'
          ? router.createUrlTree(['/welcome'])
          : router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } }),
      ),
    ),
  );
};
