import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, catchError, forkJoin, map, of, switchMap, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { ScopeCache } from '../../utils/paged-scope';
import { LectureDTO } from '../../DTO/lectures/lecture.dto';
import { CreateLectureDTO } from '../../DTO/lectures/create-lecture.dto';
import { UpdateLectureDTO } from '../../DTO/lectures/update-lecture.dto';
import { Filters } from '../../DTO/common/filters';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { LecturesApiService } from '../api/lectures-api-service';
import { ToastService } from '../local/toast-service';
import { FilesService } from './files-service';
import { SectionsService } from './sections-service';

@Injectable({ providedIn: 'root' })
export class LecturesService {
  private readonly api = inject(LecturesApiService);
  private readonly files = inject(FilesService);
  private readonly sections = inject(SectionsService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  private readonly cache = new ScopeCache<LectureDTO>();

  /** The unfiltered list, shared by the sidebar, the home page and the background refresh. */
  readonly lectures = this.cache.root.items;
  readonly total = this.cache.root.total;
  readonly loaded = this.cache.root.loaded;
  readonly hasMore = this.cache.root.hasMore;
  readonly loading = this.cache.root.loading;
  readonly error = this.cache.root.error;
  readonly live = computed(() => this.lectures().filter((lecture) => lecture.status === 2));
  readonly saving = signal(false);
  readonly actionError = signal('');

  /** The list for one filter combination, e.g. the lectures of one section. It stays here after the page closes. */
  scope(filters: Filters = {}) {
    return this.cache.scope(filters);
  }

  /** Drops one list so the next `visible` trigger loads it again. */
  reset(filters: Filters = {}): void {
    this.cache.scope(filters).reset();
    this.actionError.set('');
  }

  /** Loads the next page of a list, and does nothing while it is loading or already complete. */
  loadMore(filters: Filters = {}) {
    const scope = this.cache.scope(filters);
    if (scope.loading() || !scope.hasMore()) return EMPTY;

    return this.api.list(nextPage(scope.items().length, this.pageSize), this.pageSize, filters).pipe(
      tap((result) => scope.append(result)),
      trackRequest(scope.loading, scope.error),
      catchErrorToast('Could not load lectures.', this.toast),
    );
  }

  /** Re-reads page 1 of one list in place for background polling without flashing the UI empty. */
  refreshAll(filters: Filters = {}) {
    const scope = this.cache.scope(filters);
    return this.api.list(1, this.pageSize, filters).pipe(tap((result) => scope.refresh(result, this.pageSize)));
  }

  /** Refreshes only the lists that already hold data. */
  refreshLoaded() {
    const scopes = this.cache.loadedScopes();
    return scopes.length ? forkJoin(scopes.map((scope) => this.refreshAll(scope.filters))) : of([]);
  }

  get(id: string) {
    return this.api.get(id);
  }

  create(request: CreateLectureDTO) {
    return this.api.create(request).pipe(
      switchMap((created) =>
        this.refreshLoaded().pipe(map(() => created)),
      ),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not create this lecture.', this.toast),
    );
  }

  update(id: string, request: UpdateLectureDTO) {
    return this.api.update(id, request).pipe(
      tap(() => {
        if (request.fileId) this.files.invalidate(request.fileId);
      }),
      switchMap(() => this.refresh(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not update this lecture.', this.toast),
    );
  }

  remove(id: string, version: string) {
    return this.api.remove(id, version).pipe(
      tap(() => {
        const fileId = this.cache.find(id)?.fileId;
        if (fileId) this.files.invalidate(fileId);
        this.cache.remove(id);
      }),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not delete this lecture.', this.toast),
    );
  }

  start(id: string, version: string) {
    return this.api.start(id, version).pipe(
      switchMap(() => this.refreshWithSection(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not start this lecture.', this.toast),
    );
  }

  end(id: string, version: string) {
    return this.api.end(id, version).pipe(
      switchMap(() => this.refreshWithSection(id)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not end this lecture.', this.toast),
    );
  }

  private refresh(id: string) {
    return this.api
      .get(id)
      .pipe(
        tap((lecture) => this.cache.replace(lecture)),
      );
  }

  private refreshWithSection(id: string) {
    return this.refresh(id).pipe(
      switchMap((lecture) =>
        this.sections.loaded() || this.sections.current()?.id === lecture.sectionId
          ? this.sections.refreshItem(lecture.sectionId).pipe(catchError(() => of(undefined)))
          : of(undefined),
      ),
    );
  }
}
