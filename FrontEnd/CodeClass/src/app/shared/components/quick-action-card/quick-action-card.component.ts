import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../icon/icon.component';

export type ActionTone = 'blue' | 'success' | 'warning';

export interface QuickAction {
  link: string;
  icon: string;
  tone: ActionTone;
  title: string;
  description: string;
}

@Component({
  selector: 'app-quick-action-card',
  imports: [RouterLink, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<a
    [routerLink]="action().link"
    class="glass-interactive flex items-center gap-4 rounded-card p-5"
  >
    <span
      class="flex h-11 w-11 shrink-0 items-center justify-center rounded-full"
      [class]="iconClasses()"
      aria-hidden="true"
    >
      <app-icon [name]="action().icon" [size]="20" />
    </span>
    <div class="min-w-0">
      <h2 class="text-base font-semibold text-on-surface">{{ action().title }}</h2>
      <p class="text-body-sm text-text-secondary">{{ action().description }}</p>
    </div>
  </a>`,
})
export class QuickActionCardComponent {
  readonly action = input.required<QuickAction>();

  protected readonly iconClasses = computed(() => {
    switch (this.action().tone) {
      case 'success':
        return 'bg-success-tint text-success';
      case 'warning':
        return 'bg-warning-tint text-warning';
      default:
        return 'bg-ios-blue-tint text-ios-blue-hover';
    }
  });
}
