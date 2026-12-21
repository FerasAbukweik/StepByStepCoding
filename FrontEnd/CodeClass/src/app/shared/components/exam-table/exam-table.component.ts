import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExamDTO } from '../../../core/DTO/exams/exam.dto';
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
  readonly openCount = input(0);
  readonly loaded = input(true);
  readonly title = input('Upcoming exams');
  readonly showViewAll = input(true);
  protected readonly count = computed(() => this.total() ?? this.exams().length);
}
