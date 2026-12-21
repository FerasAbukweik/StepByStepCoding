import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

export type BadgeTone = 'neutral' | 'info' | 'success' | 'warning' | 'error' | 'live';

@Component({
  selector: 'app-status-badge',
  styleUrl: './status-badge.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span
    class="inline-flex items-center gap-1.5 rounded-full px-3 py-1 text-xs font-medium whitespace-nowrap"
    [class]="toneClasses()"
  >
    @if (tone() === 'live') {
      <span class="relative flex h-2 w-2" aria-hidden="true">
        <span
          class="live-dot-ring absolute inline-flex h-full w-full rounded-full bg-error opacity-75"
        ></span>
        <span class="relative inline-flex h-2 w-2 rounded-full bg-error"></span>
      </span>
    }
    <ng-content />
  </span>`,
})
export class StatusBadgeComponent {
  readonly tone = input<BadgeTone>('neutral');

  protected readonly toneClasses = computed(() => {
    switch (this.tone()) {
      case 'info':
        return 'bg-ios-blue-tint text-ios-blue-hover';
      case 'success':
        return 'bg-success-tint text-success';
      case 'warning':
        return 'bg-warning-tint text-warning';
      case 'error':
        return 'bg-error-tint text-error';
      case 'live':
        return 'bg-error-tint text-error uppercase tracking-wide';
      default:
        return 'status-badge';
    }
  });
}
