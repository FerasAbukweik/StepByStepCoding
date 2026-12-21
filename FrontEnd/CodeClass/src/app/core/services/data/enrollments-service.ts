import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { EnrollmentDTO } from '../../DTO/enrollments/enrollment.dto';
import { UpdateEnrollmentDTO } from '../../DTO/enrollments/update-enrollment.dto';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { EnrollmentsApiService } from '../api/enrollments-api-service';
import { ToastService } from '../local/toast-service';

@Injectable({ providedIn: 'root' })
export class EnrollmentsService {
  private readonly api = inject(EnrollmentsApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly enrollments = signal<EnrollmentDTO[]>([]);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly hasMore = computed(() => !this.loaded() || this.enrollments().length < this.total());
  readonly loading = signal(false);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly actionError = signal('');

  /** The parent (section or exam) whose items are held, so returning to it keeps them and switching drops them. */
  readonly sectionId = signal<string | null>(null);

  reset(): void {
    this.sectionId.set(null);
    this.enrollments.set([]);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.actionError.set('');
  }

  loadMore(sectionId: string) {
    if (this.sectionId() !== sectionId) {
      this.reset();
      this.sectionId.set(sectionId);
    }
    if (this.loading() || !this.hasMore()) return EMPTY;

    return this.api.list(sectionId, nextPage(this.enrollments().length, this.pageSize), this.pageSize).pipe(
      tap((result) => {
        this.enrollments.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load students.', this.toast),
    );
  }

  create(sectionId: string, studentId: string) {
    return this.api
      .create(sectionId, studentId)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not enroll this student.', this.toast),
      );
  }

  update(id: string, request: UpdateEnrollmentDTO) {
    return this.api
      .update(id, request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not update this enrollment.', this.toast),
      );
  }

  remove(id: string, version: string) {
    return this.api
      .remove(id, version)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not remove this enrollment.', this.toast),
      );
  }
}
