import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-state-panel',
  imports: [IconComponent],
  styleUrl: './state-panel.component.css',
  template: `@if (loading()) {
      <div class="glass-surface rounded-card p-6 space-y-3" role="status" aria-label="Loading">
        <div class="skeleton-pulse h-4 w-2/5 rounded-full"></div>
        <div class="skeleton-pulse h-3.5 w-full rounded-full"></div>
        <div class="skeleton-pulse h-3.5 w-4/5 rounded-full"></div>
      </div>
    } @else {
      <div
        class="glass-surface flex flex-col items-start gap-4 rounded-card p-6 sm:flex-row sm:items-center sm:justify-between"
        role="alert"
      >
        <div class="flex items-start gap-3">
          <div
            class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-error-tint text-error"
            aria-hidden="true"
          >
            <app-icon name="error" [size]="20" />
          </div>
          <div>
            <h2 class="text-base font-semibold text-on-surface">Something went wrong</h2>
            <p class="mt-1 text-body-sm text-text-secondary">{{ message() }}</p>
          </div>
        </div>
        <button type="button" class="button-secondary shrink-0" (click)="retry.emit()">
          Try again
        </button>
      </div>
    }`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatePanelComponent {
  readonly loading = input(false);
  readonly message = input('Please try again.');
  readonly retry = output<void>();
}
