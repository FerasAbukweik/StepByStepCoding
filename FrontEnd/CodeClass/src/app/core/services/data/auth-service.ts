import { HttpContext, HttpContextToken, HttpErrorResponse } from '@angular/common/http';
import { ChangePasswordDTO } from '../../DTO/auth/change-password.dto';
import { apiError } from '../../utils/api-error';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, finalize, shareReplay, switchMap, tap } from 'rxjs';
import { ToastService } from '../local/toast-service';
import { AuthApiService } from '../api/auth-api-service';
import { UserDTO } from '../../DTO/auth/user.dto';
import { LoginDTO } from '../../DTO/auth/login.dto';
import { UserRole } from '../../enums/user-role';

export const USER_STORAGE_KEY = 'codeclass.user';
export const SKIP_AUTH_REDIRECT = new HttpContextToken<boolean>(() => false);

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(AuthApiService);
  private readonly toast = inject(ToastService);
  private readonly currentUser = signal<UserDTO | null>(this.readSavedUser());
  private meRequest?: Observable<UserDTO>;
  private refreshRequest?: Observable<void>;

  readonly passwordSaving = signal(false);
  readonly passwordError = signal('');

  readonly user = this.currentUser.asReadonly();

  login(request: LoginDTO) {
    return this.api.login(request).pipe(
      catchErrorToast((error) => {
        if (error instanceof HttpErrorResponse) {
          if (error.status === 401) return 'Invalid student ID or password.';
          if (error.status === 429) return 'Too many sign-in attempts. Please try again later.';
          if (error.status === 0) return apiError(error);
        }

        return 'Sign-in is temporarily unavailable. Please try again later.';
      }, this.toast),
      switchMap(() => this.me()),
      catchErrorToast('Could not load your account. Please try again.', this.toast),
    );
  }

  // A saved profile makes the shell immediate; only Me verifies authentication.
  me(options?: { silent?: boolean }): Observable<UserDTO> {
    if (this.meRequest) return this.meRequest;

    const context = options?.silent ? new HttpContext().set(SKIP_AUTH_REDIRECT, true) : undefined;

    this.meRequest = this.api.me(context).pipe(
      tap({
        next: (user) => {
          this.currentUser.set(user);
          try {
            localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(user));
          } catch {}
        },
        error: (error) => {
          if (error instanceof HttpErrorResponse && error.status === 401) {
            this.clearUser();
          }
        },
      }),
      finalize(() => {
        this.meRequest = undefined;
      }),
      shareReplay({ bufferSize: 1, refCount: false }),
    );
    return this.meRequest;
  }

  clearUser(): void {
    this.currentUser.set(null);
    try {
      localStorage.removeItem(USER_STORAGE_KEY);
    } catch {}
  }

  refresh(): Observable<void> {
    if (this.refreshRequest) return this.refreshRequest;

    this.refreshRequest = this.api.refresh().pipe(
      finalize(() => {
        this.refreshRequest = undefined;
      }),
      shareReplay({ bufferSize: 1, refCount: false }),
    );
    return this.refreshRequest;
  }

  logout() {
    return this.api.logout().pipe(
      tap(() => this.endSession()),
      catchErrorToast('Could not sign out. Please try again.', this.toast),
    );
  }

  changePassword(request: ChangePasswordDTO) {
    this.passwordSaving.set(true);
    this.passwordError.set('');
    return this.api.changePassword(request).pipe(
      tap(() => this.endSession({ changed: '1' })),
      tap({ error: (error) => this.passwordError.set(apiError(error)) }),
      catchErrorToast('Could not change your password.', this.toast),
      finalize(() => this.passwordSaving.set(false)),
    );
  }

  /** Leaves through a full page load, which also drops every in-memory cache of the old account. */
  endSession(params: Record<string, string> = {}): void {
    try {
      localStorage.removeItem(USER_STORAGE_KEY);
    } catch {}
    const query = new URLSearchParams(params).toString();
    window.location.assign(query ? `/login?${query}` : '/login');
  }

  hasRole(role: UserRole): boolean {
    return this.currentUser()?.role === role;
  }

  canTeach(): boolean {
    return this.hasRole(UserRole.Instructor) || this.hasRole(UserRole.Admin);
  }

  private readSavedUser(): UserDTO | null {
    try {
      const value: unknown = JSON.parse(localStorage.getItem(USER_STORAGE_KEY) ?? 'null');
      if (!value || typeof value !== 'object') return null;
      const user = value as Partial<UserDTO>;
      return typeof user.id === 'string' &&
        typeof user.fullName === 'string' &&
        typeof user.email === 'string' &&
        typeof user.studentId === 'string' &&
        Object.values(UserRole).includes(user.role as UserRole)
        ? (user as UserDTO)
        : null;
    } catch {
      return null;
    }
  }
}
