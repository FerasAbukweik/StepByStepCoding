import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { LectureStatus } from '../../../core/enums/lecture-status';
import { BadgeTone, StatusBadgeComponent } from '../status-badge/status-badge.component';

@Component({
  selector: 'app-lecture-status',
  imports: [StatusBadgeComponent],
  template: `<app-status-badge [tone]="tone()">{{ label() }}</app-status-badge>`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LectureStatusComponent {
  readonly status = input<LectureStatus>(LectureStatus.Scheduled);

  protected readonly tone = computed<BadgeTone>(() =>
    this.status() === LectureStatus.Live
      ? 'live'
      : this.status() === LectureStatus.Scheduled
        ? 'info'
        : 'neutral',
  );

  protected readonly label = computed(() =>
    this.status() === LectureStatus.Live
      ? 'Live now'
      : this.status() === LectureStatus.Ended
        ? 'Ended'
        : 'Scheduled',
  );
}
