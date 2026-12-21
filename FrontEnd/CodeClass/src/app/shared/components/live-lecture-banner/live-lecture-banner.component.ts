import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LectureDTO } from '../../../core/DTO/lectures/lecture.dto';

@Component({
  selector: 'app-live-lecture-banner',
  imports: [DatePipe, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<section
    aria-label="Live lecture"
    class="live-banner-glass flex flex-col justify-between gap-5 rounded-card p-6 sm:flex-row sm:items-center"
  >
    <div class="flex min-w-0 flex-col gap-1.5">
      <div class="flex items-center gap-2">
        <span class="relative flex h-2.5 w-2.5" aria-hidden="true">
          <span
            class="live-dot-ring absolute inline-flex h-full w-full rounded-full bg-error opacity-75"
          ></span>
          <span class="relative inline-flex h-2.5 w-2.5 rounded-full bg-error"></span>
        </span>
        <span class="text-xs font-semibold uppercase tracking-wide text-error">Live now</span>
      </div>
      <h2 class="truncate text-headline-md font-semibold text-on-surface">
        {{ lecture().title }}
      </h2>
      <p class="text-body-sm text-text-secondary">
        @if (lecture().courseName) {
          {{ lecture().courseName }} ·
        }
        {{ lecture().instructorName || 'Instructor' }}
        @if (lecture().startedAt) {
          · Started {{ lecture().startedAt | date: 'HH:mm' }}
        }
      </p>
    </div>

    <a [routerLink]="['/lectures', lecture().id]" class="button-primary shrink-0">
      Join lecture
    </a>
  </section>`,
})
export class LiveLectureBannerComponent {
  readonly lecture = input.required<LectureDTO>();
}
