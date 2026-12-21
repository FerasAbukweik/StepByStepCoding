import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { LectureDTO } from '../../../core/DTO/lectures/lecture.dto';
import { EmptyStateComponent } from '../empty-state/empty-state.component';
import { LectureRowComponent } from '../lecture-row/lecture-row.component';

@Component({
  selector: 'app-lecture-table',
  imports: [LectureRowComponent, EmptyStateComponent],
  templateUrl: './lecture-table.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LectureTableComponent {
  readonly manage = input(false);
  readonly edit = output<LectureDTO>();
  readonly changeStatus = output<LectureDTO>();
  readonly remove = output<LectureDTO>();
  readonly lectures = input.required<LectureDTO[]>();
  readonly total = input<number | null>(null);
  readonly loaded = input(true);
  readonly title = input('Recent lectures');

  protected readonly count = computed(() => this.total() ?? this.lectures().length);
}
