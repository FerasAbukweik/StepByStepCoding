import { Injectable, inject, signal } from '@angular/core';
import { forkJoin, map, of, switchMap, tap } from 'rxjs';
import { SubmissionDetailDTO } from '../../DTO/submissions/submission-detail.dto';
import { SubmitCodeDTO } from '../../DTO/submissions/submit-code.dto';
import { GradeSubmissionDTO } from '../../DTO/submissions/grade-submission.dto';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { SubmissionsApiService } from '../api/submissions-api-service';
import { ToastService } from '../local/toast-service';
import { AttemptsService } from './attempts-service';

@Injectable({ providedIn: 'root' })
export class SubmissionsService {
  private readonly api = inject(SubmissionsApiService);
  private readonly attempts = inject(AttemptsService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly submissions = signal<SubmissionDetailDTO[]>([]);
  readonly current = signal<SubmissionDetailDTO | null>(null);
  readonly refreshRequired = signal(false);
  readonly saving = signal(false);
  readonly actionError = signal('');

  reset(): void {
    this.submissions.set([]);
    this.current.set(null);
    this.refreshRequired.set(false);
    this.actionError.set('');
  }

  get(id: string) {
    return this.api.get(id);
  }

  /** Reads only the submission for one question instead of every page. */
  forQuestion(attemptId: string, questionId: string) {
    return this.api.list(attemptId, 1, this.pageSize, questionId).pipe(
      switchMap((result) => {
        const submission = result.items.find((item) => item.questionId === questionId);
        return submission ? this.api.get(submission.id) : of(null);
      }),
      tap((submission) => {
        if (submission) this.accept(submission);
      }),
    );
  }

  submit(request: SubmitCodeDTO) {
    return this.api.submit(request).pipe(
      tap(() => this.refreshRequired.set(true)),
      switchMap((created) =>
        forkJoin({
          submission: this.api.get(created.id),
          attempt: this.attempts.refresh(request.attemptId),
        }).pipe(
          tap(({ submission }) => this.accept(submission)),
          map(() => created),
        ),
      ),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not submit this answer.', this.toast),
    );
  }

  grade(id: string, request: GradeSubmissionDTO) {
    return this.api.grade(id, request).pipe(
      tap(() => this.refreshRequired.set(true)),
      switchMap(() => this.api.get(id)),
      tap((submission) => this.accept(submission)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not save this mark.', this.toast),
    );
  }

  private accept(submission: SubmissionDetailDTO): void {
    const known = this.submissions().some((item) => item.id === submission.id);
    this.submissions.update((items) =>
      known ? items.map((item) => (item.id === submission.id ? submission : item)) : [submission],
    );
    this.current.set(submission);
    this.refreshRequired.set(false);
  }
}
