import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExamDTO } from '../../../core/DTO/exams/exam.dto';
import { ExamStatus } from '../../../core/enums/exam-status';
import { EmptyStateComponent } from '../empty-state/empty-state.component';
import { ExamRowComponent } from '../exam-row/exam-row.component';
import { StatusBadgeComponent } from '../status-badge/status-badge.component';

@Component({
  selector: 'app-exam-table',
  imports: [RouterLink, ExamRowComponent, EmptyStateComponent, StatusBadgeComponent],
  templateUrl: './exam-table.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExamTableComponent {
  readonly exams = input.required<ExamDTO[]>();
  readonly total = input<number | null>(null);
  readonly loaded = input(true);
  readonly title = input('Upcoming exams');
  readonly showViewAll = input(true);
  private readonly now = signal(Date.now());
  protected readonly count = computed(() => this.total() ?? this.exams().length);
  protected readonly openCount = computed(
    () => this.exams().filter((exam) => this.isOpen(exam)).length,
  );

  constructor() {
    const timer = setInterval(() => this.now.set(Date.now()), 30000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  isOpen(exam: ExamDTO): boolean {
    return (
      exam.status === ExamStatus.Published &&
      new Date(exam.startsAt).getTime() <= this.now() &&
      new Date(exam.deadline).getTime() > this.now()
    );
  }
}
