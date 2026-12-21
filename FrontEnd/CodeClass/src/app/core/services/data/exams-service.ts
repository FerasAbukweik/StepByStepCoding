import { Injectable, Signal, WritableSignal, inject, signal } from '@angular/core';
import { EMPTY, map, switchMap, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { PagedScope, ScopeCache } from '../../utils/paged-scope';
import { ExamStatus } from '../../enums/exam-status';
import { ExamDTO } from '../../DTO/exams/exam.dto';
import { CreateExamDTO } from '../../DTO/exams/create-exam.dto';
import { UpdateExamDTO } from '../../DTO/exams/update-exam.dto';
import { Filters } from '../../DTO/common/filters';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { ExamsApiService } from '../api/exams-api-service';
import { ToastService } from '../local/toast-service';

@Injectable({ providedIn: 'root' })
export class ExamsService {
  private readonly api = inject(ExamsApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  private readonly cache = new ScopeCache<ExamDTO>();
  private readonly openCounts = new Map<PagedScope<ExamDTO>, WritableSignal<number>>();

  /** The unfiltered list, shared by the sidebar, the home page and the background refresh. */
  readonly exams = this.cache.root.items;
  readonly current = signal<ExamDTO | null>(null);
  readonly total = this.cache.root.total;
  readonly openCount = this.openCountSignal(this.cache.root).asReadonly();
  readonly loaded = this.cache.root.loaded;
  readonly hasMore = this.cache.root.hasMore;
  readonly loading = this.cache.root.loading;
  readonly error = this.cache.root.error;
  readonly saving = signal(false);
  readonly actionError = signal('');

  /** The list for one filter combination, e.g. the exams of one section. It stays here after the page closes. */
  scope(filters: Filters = {}) {
    return this.cache.scope(filters);
  }

  openCountOf(filters: Filters = {}): Signal<number> {
    return this.openCountSignal(this.cache.scope(filters)).asReadonly();
  }

  /** Drops one list so the next `visible` trigger loads it again. */
  reset(filters: Filters = {}): void {
    const scope = this.cache.scope(filters);
    scope.reset();
    this.openCountSignal(scope).set(0);
    this.actionError.set('');
  }

  /** Loads the next page of a list, and does nothing while it is loading or already complete. */
  loadMore(filters: Filters = {}) {
    const scope = this.cache.scope(filters);
    if (scope.loading() || !scope.hasMore()) return EMPTY;

    return this.api.list(nextPage(scope.items().length, this.pageSize), this.pageSize, filters).pipe(
      tap((result) => {
        scope.append(result);
        this.openCountSignal(scope).set(result.openExamsCount);
      }),
      trackRequest(scope.loading, scope.error),
      catchErrorToast('Could not load exams.', this.toast),
    );
  }

  get(id: string) {
    return this.api.get(id);
  }

  /** Re-reads one exam and replaces it wherever this service holds it. */
  refresh(id: string) {
    return this.api.get(id).pipe(
      tap((exam) => {
        if (!this.current() || this.current()?.id === id) this.current.set(exam);
        const nowOpen = this.isOpen(exam);
        for (const scope of this.cache.loadedScopes()) {
          const existing = scope.items().find((item) => item.id === id);
          if (!existing) continue;
          const delta = (nowOpen ? 1 : 0) - (this.isOpen(existing) ? 1 : 0);
          if (delta !== 0) {
            this.openCountSignal(scope).update((count) => Math.max(0, count + delta));
          }
        }
        this.cache.replace(exam);
      }),
    );
  }

  create(request: CreateExamDTO) {
    return this.api
      .create(request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not create this exam.', this.toast),
      );
  }

  update(id: string, request: UpdateExamDTO) {
    return this.api.update(id, request).pipe(
      switchMap(() => this.refresh(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not update this exam.', this.toast),
    );
  }

  remove(id: string, version: string) {
    return this.api.remove(id, version).pipe(
      tap(() => {
        for (const scope of this.cache.loadedScopes()) {
          const existing = scope.items().find((item) => item.id === id);
          if (existing && this.isOpen(existing)) {
            this.openCountSignal(scope).update((count) => Math.max(0, count - 1));
          }
        }
        this.cache.remove(id);
        if (this.current()?.id === id) this.current.set(null);
      }),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not delete this exam.', this.toast),
    );
  }

  publish(id: string, version: string) {
    return this.api.publish(id, version).pipe(
      switchMap(() => this.refresh(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not publish this exam.', this.toast),
    );
  }

  close(id: string, version: string) {
    return this.api.close(id, version).pipe(
      switchMap(() => this.refresh(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not close this exam.', this.toast),
    );
  }

  private openCountSignal(scope: PagedScope<ExamDTO>): WritableSignal<number> {
    let count = this.openCounts.get(scope);
    if (!count) {
      count = signal(0);
      this.openCounts.set(scope, count);
    }
    return count;
  }

  private isOpen(exam: ExamDTO): boolean {
    const now = Date.now();
    return (
      exam.status === ExamStatus.Published &&
      new Date(exam.startsAt).getTime() <= now &&
      new Date(exam.deadline).getTime() > now
    );
  }
}
