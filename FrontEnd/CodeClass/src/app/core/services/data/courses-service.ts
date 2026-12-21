import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { CourseDTO } from '../../DTO/courses/course.dto';
import { CreateCourseDTO } from '../../DTO/courses/create-course.dto';
import { UpdateCourseDTO } from '../../DTO/courses/update-course.dto';
import { Filters } from '../../DTO/common/filters';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { CoursesApiService } from '../api/courses-api-service';
import { ToastService } from '../local/toast-service';

@Injectable({ providedIn: 'root' })
export class CoursesService {
  private readonly api = inject(CoursesApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly courses = signal<CourseDTO[]>([]);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly hasMore = computed(() => !this.loaded() || this.courses().length < this.total());
  readonly loading = signal(false);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly actionError = signal('');

  reset(): void {
    this.courses.set([]);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.actionError.set('');
  }

  loadMore(filters: Filters = {}) {
    if (this.loading() || !this.hasMore()) return EMPTY;

    return this.api.list(nextPage(this.courses().length, this.pageSize), this.pageSize, filters).pipe(
      tap((result) => {
        this.courses.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load courses.', this.toast),
    );
  }

  /** Reads one page for a form that does its own paging, leaving `courses` untouched. */
  list(page: number) {
    return this.api.list(page, this.pageSize);
  }

  get(id: string) {
    return this.api.get(id);
  }

  create(request: CreateCourseDTO) {
    return this.api
      .create(request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not create this course.', this.toast),
      );
  }

  update(id: string, request: UpdateCourseDTO) {
    return this.api
      .update(id, request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not update this course.', this.toast),
      );
  }

  remove(id: string, version: string) {
    return this.api
      .remove(id, version)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not delete this course.', this.toast),
      );
  }
}
