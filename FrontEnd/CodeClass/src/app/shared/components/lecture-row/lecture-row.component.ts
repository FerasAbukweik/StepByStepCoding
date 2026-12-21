import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LectureDTO } from '../../../core/DTO/lectures/lecture.dto';
import { LectureStatus } from '../../../core/enums/lecture-status';
import { AuthService } from '../../../core/services/data/auth-service';
import { IconComponent } from '../icon/icon.component';
import { LectureStatusComponent } from '../lecture-status/lecture-status.component';

@Component({
  selector: 'app-lecture-row',
  imports: [DatePipe, RouterLink, IconComponent, LectureStatusComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<article
    class="glass-interactive flex flex-col justify-between gap-4 rounded-card px-6 py-4 sm:flex-row sm:items-center"
    [class.live-banner-glass]="lecture().status === LectureStatus.Live"
  >
    <div class="flex min-w-0 flex-col gap-1">
      <div class="flex flex-wrap items-center gap-2.5">
        @if (lecture().fileId && (lecture().status !== LectureStatus.Scheduled || auth.canTeach())) {
          <a
            [routerLink]="['/lectures', lecture().id]"
            class="truncate text-base font-semibold text-on-surface hover:text-ios-blue-hover"
          >
            {{ lecture().title }}
          </a>
        } @else {
          <span class="truncate text-base font-semibold text-on-surface">
            {{ lecture().title }}
          </span>
        }
        <app-lecture-status [status]="lecture().status" />
      </div>
      <p class="truncate text-body-sm text-text-secondary">
        @if (lecture().courseName) {
          {{ lecture().courseName }} ·
        }
        {{ lecture().instructorName || 'Instructor' }}
        @if (lecture().startedAt; as startedAt) {
          · <span class="tabular-nums">Started {{ startedAt | date: 'MMM d, HH:mm' }}</span>
        }
      </p>
    </div>

    <div class="flex flex-wrap items-center justify-end gap-2">
      @if (lecture().fileId && (lecture().status !== LectureStatus.Scheduled || auth.canTeach())) {
        <a
          [routerLink]="['/lectures', lecture().id]"
          [class]="lecture().status === LectureStatus.Live ? 'button-primary' : 'button-secondary'"
        >
          {{
            lecture().status === LectureStatus.Ended
              ? 'Saved code'
              : lecture().status === LectureStatus.Live
                ? 'Join lecture'
                : 'Open file'
          }}
        </a>
      } @else if (!manage()) {
        <span class="text-xs text-text-muted">Available shortly</span>
      }

      @if (manage()) {
        @if (lecture().status === LectureStatus.Scheduled) {
          <button type="button" class="button-secondary" (click)="edit.emit(lecture())">
            {{ lecture().fileId ? 'Edit' : 'Set up file' }}
          </button>
          <button
            type="button"
            class="icon-button text-error"
            aria-label="Delete lecture"
            (click)="remove.emit(lecture())"
          >
            <app-icon name="delete" [size]="16" />
          </button>
        }
        @if (lecture().status !== LectureStatus.Ended && lecture().fileId) {
          <button
            type="button"
            [class]="lecture().status === LectureStatus.Live ? 'button-danger-subtle' : 'button-primary'"
            (click)="changeStatus.emit(lecture())"
          >
            {{ lecture().status === LectureStatus.Scheduled ? 'Start' : 'End' }}
          </button>
        }
      }
    </div>
  </article>`,
})
export class LectureRowComponent {
  protected readonly auth = inject(AuthService);
  protected readonly LectureStatus = LectureStatus;

  readonly lecture = input.required<LectureDTO>();
  readonly manage = input(false);
  readonly edit = output<LectureDTO>();
  readonly changeStatus = output<LectureDTO>();
  readonly remove = output<LectureDTO>();
}
