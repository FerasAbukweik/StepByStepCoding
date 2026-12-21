import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

export type AvatarTone = 'blue' | 'success' | 'warning';
export type AvatarSize = 'sm' | 'md' | 'lg';

@Component({
  selector: 'app-user-avatar',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span
    class="inline-flex shrink-0 items-center justify-center rounded-full font-medium"
    [class]="classes()"
    aria-hidden="true"
  >
    {{ initials() }}
  </span>`,
})
export class UserAvatarComponent {
  readonly name = input('');
  readonly size = input<AvatarSize>('md');
  readonly tone = input<AvatarTone>('blue');

  protected readonly initials = computed(() => {
    const parts = this.name().trim().split(/\s+/).filter(Boolean);
    if (!parts.length) return '?';
    if (parts.length === 1) return parts[0].slice(0, 1).toUpperCase();
    return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
  });

  protected readonly classes = computed(() => {
    const size =
      this.size() === 'sm'
        ? 'h-8 w-8 text-xs'
        : this.size() === 'lg'
          ? 'h-14 w-14 text-lg font-semibold'
          : 'h-10 w-10 text-sm';

    const tone =
      this.tone() === 'success'
        ? 'bg-success-tint text-success'
        : this.tone() === 'warning'
          ? 'bg-warning-tint text-warning'
          : 'bg-ios-blue-tint text-ios-blue-hover';

    return `${size} ${tone}`;
  });
}
