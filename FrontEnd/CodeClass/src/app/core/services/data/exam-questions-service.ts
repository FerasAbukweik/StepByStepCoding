import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, forkJoin, map, of, switchMap, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { ExamQuestionDTO } from '../../DTO/examquestions/exam-question.dto';
import { CreateExamQuestionsDTO } from '../../DTO/examquestions/create-exam-questions.dto';
import { UpdateExamQuestionDTO } from '../../DTO/examquestions/update-exam-question.dto';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { ExamQuestionsApiService } from '../api/exam-questions-api-service';
import { ToastService } from '../local/toast-service';
import { ExamsService } from './exams-service';

@Injectable({ providedIn: 'root' })
export class ExamQuestionsService {
  private readonly api = inject(ExamQuestionsApiService);
  private readonly exams = inject(ExamsService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly questions = signal<ExamQuestionDTO[]>([]);
  readonly current = signal<ExamQuestionDTO | null>(null);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly hasMore = computed(() => !this.loaded() || this.questions().length < this.total());
  readonly loading = signal(false);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly actionError = signal('');

  /** The parent (section or exam) whose items are held, so returning to it keeps them and switching drops them. */
  private key: string | null = null;
  private readonly questionsById = new Map<string, ExamQuestionDTO>();

  reset(): void {
    this.key = null;
    this.questionsById.clear();
    this.questions.set([]);
    this.current.set(null);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.actionError.set('');
  }

  loadMore(examId: string) {
    const key = examId;
    if (this.key !== key) {
      this.reset();
      this.key = key;
    }
    if (this.loading() || !this.hasMore()) return EMPTY;

    return this.api.list(examId, nextPage(this.questions().length, this.pageSize), this.pageSize).pipe(
      tap((result) => {
        for (const item of result.items) this.questionsById.set(item.id, item);
        this.questions.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load questions.', this.toast),
    );
  }

  get(id: string) {
    const cached =
      this.questionsById.get(id) ?? this.questions().find((question) => question.id === id);
    if (cached) {
      this.questionsById.set(cached.id, cached);
      return of(cached);
    }

    return this.api.get(id).pipe(tap((question) => this.questionsById.set(question.id, question)));
  }

  createQuestions(request: CreateExamQuestionsDTO) {
    return this.api.createQuestions(request).pipe(
      switchMap((created) => this.refreshExam(request.examId).pipe(map(() => created))),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not add the questions.', this.toast),
    );
  }

  update(id: string, request: UpdateExamQuestionDTO) {
    return this.api.update(id, request).pipe(
      switchMap(() => this.refreshExam(request.examId)),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not update this question.', this.toast),
    );
  }

  remove(id: string, version: string) {
    return this.get(id).pipe(
      switchMap((question) =>
        this.api.remove(id, version).pipe(switchMap(() => this.refreshExam(question.examId))),
      ),
      map(() => undefined),
      trackRequest(this.saving, this.actionError),
      catchErrorToast('Could not delete this question.', this.toast),
    );
  }

  /** A question change also changes the exam's version and totals. */
  private refreshExam(examId: string) {
    this.reset();
    return forkJoin([this.exams.refresh(examId), this.loadMore(examId)]);
  }
}
