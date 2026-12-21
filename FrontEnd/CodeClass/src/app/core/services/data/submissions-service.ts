import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { catchError, forkJoin, map, of, switchMap, tap, throwError } from 'rxjs';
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

  readonly submissions = signal<SubmissionDetailDTO[]>([]);
  readonly current = signal<SubmissionDetailDTO | null>(null);
  readonly refreshRequired = signal(false);
  readonly saving = signal(false);
  readonly actionError = signal('');

  private readonly byQuestion = new Map<string, SubmissionDetailDTO>();

  reset(): void {
    this.byQuestion.clear();
    this.submissions.set([]);
    this.current.set(null);
    this.refreshRequired.set(false);
    this.actionError.set('');
  }

  get(id: string) {
    return this.api.get(id);
  }

  /** Reads the single submission for (attemptId, questionId) directly, using the in-memory map once loaded. */
  forQuestion(attemptId: string, questionId: string) {
    const key = `${attemptId}:${questionId}`;
    const cached =
      this.byQuestion.get(key) ??
      this.submissions().find(
        (item) => item.attemptId === attemptId && item.questionId === questionId,
      );
    if (cached) {
      this.byQuestion.set(key, cached);
      this.current.set(cached);
      return of(cached);
    }

    return this.api.forQuestion(attemptId, questionId).pipe(
      catchError((error) =>
        error instanceof HttpErrorResponse && error.status === 404
          ? of(null)
          : throwError(() => error),
      ),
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
      switchMap((submission) => this.attempts.refresh(submission.attemptId)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not save this mark.', this.toast),
    );
  }

  private accept(submission: SubmissionDetailDTO): void {
    this.byQuestion.set(`${submission.attemptId}:${submission.questionId}`, submission);
    const known = this.submissions().some((item) => item.id === submission.id);
    this.submissions.update((items) =>
      known ? items.map((item) => (item.id === submission.id ? submission : item)) : [...items, submission],
    );
    this.current.set(submission);
    this.refreshRequired.set(false);
  }
}
