import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { SectionDTO } from '../../DTO/sections/section.dto';
import { CreateSectionDTO } from '../../DTO/sections/create-section.dto';
import { UpdateSectionDTO } from '../../DTO/sections/update-section.dto';
import { Filters } from '../../DTO/common/filters';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { SectionsApiService } from '../api/sections-api-service';
import { ToastService } from '../local/toast-service';

@Injectable({ providedIn: 'root' })
export class SectionsService {
  private readonly api = inject(SectionsApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly sections = signal<SectionDTO[]>([]);
  readonly current = signal<SectionDTO | null>(null);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly hasMore = computed(() => !this.loaded() || this.sections().length < this.total());
  readonly loading = signal(false);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly actionError = signal('');

  reset(): void {
    this.sections.set([]);
    this.current.set(null);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.actionError.set('');
  }

  loadMore(filters: Filters = {}) {
    if (this.loading() || !this.hasMore()) return EMPTY;

    return this.api.list(nextPage(this.sections().length, this.pageSize), this.pageSize, filters).pipe(
      tap((result) => {
        this.sections.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load sections.', this.toast),
    );
  }

  /** Reads one page for a form that does its own paging, leaving `sections` untouched. */
  list(page: number) {
    return this.api.list(page, this.pageSize);
  }

  get(id: string) {
    return this.api.get(id);
  }

  /** Re-reads one section and replaces it wherever this service holds it. */
  refreshItem(id: string) {
    return this.api.get(id).pipe(
      tap((section) => {
        if (this.current()?.id === id) this.current.set(section);
        this.sections.update((items) =>
          items.some((item) => item.id === id)
            ? items.map((item) => (item.id === id ? section : item))
            : items,
        );
      }),
    );
  }

  create(request: CreateSectionDTO) {
    return this.api
      .create(request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not create this section.', this.toast),
      );
  }

  update(id: string, request: UpdateSectionDTO) {
    return this.api
      .update(id, request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not update this section.', this.toast),
      );
  }

  remove(id: string, version: string) {
    return this.api
      .remove(id, version)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not delete this section.', this.toast),
      );
  }
}
