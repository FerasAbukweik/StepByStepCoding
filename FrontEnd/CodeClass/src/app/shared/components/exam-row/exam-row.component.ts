import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExamDTO } from '../../../core/DTO/exams/exam.dto';
import { ExamStatus } from '../../../core/enums/exam-status';
import { IconComponent } from '../icon/icon.component';
import { BadgeTone, StatusBadgeComponent } from '../status-badge/status-badge.component';

@Component({
  selector: 'app-exam-row',
  imports: [DatePipe, RouterLink, IconComponent, StatusBadgeComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<a
    [routerLink]="['/exams', exam().id]"
    class="glass-interactive flex flex-col justify-between gap-4 rounded-card px-6 py-4 sm:flex-row sm:items-center"
  >
    <div class="flex min-w-0 flex-col gap-1">
      <span class="truncate text-base font-semibold text-on-surface">{{ exam().title }}</span>
      <span class="truncate text-body-sm text-text-secondary">
        @if (exam().courseName || exam().sectionName) {
          {{ exam().courseName }}
          @if (exam().courseName && exam().sectionName) {
            ·
          }
          {{ exam().sectionName }} ·
        }
        {{ exam().durationMinutes }} min ·
        <span class="font-medium text-on-surface tabular-nums">
          {{ exam().totalMark }} {{ exam().totalMark === 1 ? 'mark' : 'marks' }}
        </span>
      </span>
    </div>

    <div class="flex flex-wrap items-center justify-between gap-3 sm:justify-end">
      <app-status-badge [tone]="badgeTone()">{{ statusLabel() }}</app-status-badge>
      <span class="text-body-sm tabular-nums text-text-secondary">
        Ends {{ exam().deadline | date: 'MMM d, HH:mm' }}
      </span>
      <app-icon name="chevron_right" class="text-text-muted" [size]="18" />
    </div>
  </a>`,
})
export class ExamRowComponent {
  readonly exam = input.required<ExamDTO>();

  protected readonly statusLabel = computed(() => {
    const exam = this.exam();
    if (exam.status === ExamStatus.Draft) return 'Draft';
    if (exam.status === ExamStatus.Closed || Date.now() >= new Date(exam.deadline).getTime())
      return 'Closed';
    return Date.now() < new Date(exam.startsAt).getTime() ? 'Upcoming' : 'Open';
  });

  protected readonly badgeTone = computed<BadgeTone>(() => {
    switch (this.statusLabel()) {
      case 'Open':
        return 'success';
      case 'Upcoming':
        return 'warning';
      case 'Draft':
        return 'info';
      default:
        return 'neutral';
    }
  });
}
