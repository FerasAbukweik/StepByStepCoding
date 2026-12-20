import { WritableSignal } from '@angular/core';
import { MonoTypeOperatorFunction, defer, finalize, tap } from 'rxjs';
import { apiError } from '../utils/api-error';

/** Keeps `busy` true while the request runs and stores its failure message in `error`. */
export function trackRequest<T>(
  busy: WritableSignal<boolean>,
  error: WritableSignal<string>,
): MonoTypeOperatorFunction<T> {
  return (request) =>
    defer(() => {
      busy.set(true);
      error.set('');
      return request.pipe(
        tap({ error: (failure) => error.set(apiError(failure)) }),
        finalize(() => busy.set(false)),
      );
    });
}
