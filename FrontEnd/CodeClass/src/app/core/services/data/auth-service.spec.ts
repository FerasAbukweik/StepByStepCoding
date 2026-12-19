import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthApiService } from '../api/auth-api-service';
import { ToastService } from '../local/toast-service';
import { AuthService } from './auth-service';

describe('AuthService login', () => {
  const request = { studentId: 'student', password: 'test' };
  const api = { login: vi.fn(), me: vi.fn() };
  const toast = { error: vi.fn() };

  beforeEach(() => {
    vi.resetAllMocks();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthApiService, useValue: api },
        { provide: ToastService, useValue: toast },
        { provide: Router, useValue: {} },
      ],
    });
  });

  it.each([
    [401, 'Invalid student ID or password.'],
    [429, 'Too many sign-in attempts. Please try again later.'],
    [500, 'Sign-in is temporarily unavailable. Please try again later.'],
  ] as const)('distinguishes login failure %i', (status, message) => {
    api.login.mockReturnValue(throwError(() => new HttpErrorResponse({ status })));

    TestBed.inject(AuthService).login(request).subscribe();

    expect(toast.error).toHaveBeenCalledExactlyOnceWith(message);
    expect(api.me).not.toHaveBeenCalled();
  });

  it('reports profile failures separately after login succeeds', () => {
    api.login.mockReturnValue(of(undefined));
    api.me.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 401 })));

    TestBed.inject(AuthService).login(request).subscribe();

    expect(toast.error).toHaveBeenCalledExactlyOnceWith(
      'Could not load your account. Please try again.',
    );
  });
});
