import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-empty-state',
  imports: [IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div
    class="glass-surface flex flex-col items-center justify-center gap-3 rounded-card p-8 text-center"
  >
    <div
      class="flex h-12 w-12 items-center justify-center rounded-full bg-ios-blue-tint text-ios-blue-hover"
      aria-hidden="true"
    >
      <app-icon [name]="icon()" [size]="22" />
    </div>
    @if (title()) {
      <p class="text-base font-semibold text-on-surface">{{ title() }}</p>
    }
    <p class="max-w-md text-body-sm text-text-secondary">{{ message() }}</p>
    <ng-content />
  </div>`,
})
export class EmptyStateComponent {
  readonly icon = input('event_available');
  readonly title = input('');
  readonly message = input.required<string>();
}
