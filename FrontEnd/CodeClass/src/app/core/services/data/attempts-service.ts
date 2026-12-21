import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, map, switchMap, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { ExamAttemptDTO } from '../../DTO/examattempts/exam-attempt.dto';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { AttemptsApiService } from '../api/attempts-api-service';
import { ToastService } from '../local/toast-service';

@Injectable({ providedIn: 'root' })
export class AttemptsService {
  private readonly api = inject(AttemptsApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly attempts = signal<ExamAttemptDTO[]>([]);
  readonly current = signal<ExamAttemptDTO | null>(null);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly hasMore = computed(() => !this.loaded() || this.attempts().length < this.total());
  readonly refreshRequired = signal(false);
  readonly saving = signal(false);
  readonly actionError = signal('');

  /** The parent (section or exam) whose items are held, so returning to it keeps them and switching drops them. */
  private key: string | null = null;

  reset(): void {
    this.key = null;
    this.attempts.set([]);
    this.current.set(null);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.refreshRequired.set(false);
    this.actionError.set('');
  }

  loadMore(examId?: string) {
    const key = examId ?? '';
    if (this.key !== key) {
      this.reset();
      this.key = key;
    }
    if (this.loading() || !this.hasMore()) return EMPTY;

    return this.api.list(examId, nextPage(this.attempts().length, this.pageSize), this.pageSize).pipe(
      tap((result) => {
        this.attempts.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load attempts.', this.toast),
    );
  }

  get(id: string) {
    return this.api.get(id);
  }

  /** Re-reads one attempt and makes it the current one. */
  refresh(id: string) {
    return this.api.get(id).pipe(
      tap((attempt) => {
        this.current.set(attempt);
        this.refreshRequired.set(false);
        this.attempts.update((items) =>
          items.map((item) => (item.id === attempt.id ? { ...item, ...attempt } : item)),
        );
      }),
    );
  }

  start(examId: string) {
    return this.api.start(examId).pipe(
      tap(() => this.refreshRequired.set(true)),
      switchMap((created) => this.refresh(created.id).pipe(map(() => created))),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not start this attempt.', this.toast),
    );
  }

  finish(id: string, version: string) {
    return this.api.finish(id, version).pipe(
      tap(() => this.refreshRequired.set(true)),
      switchMap(() => this.refresh(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not finish this attempt.', this.toast),
    );
  }
}
