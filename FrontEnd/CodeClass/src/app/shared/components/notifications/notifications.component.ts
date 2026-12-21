import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NotificationDTO } from '../../../core/DTO/realtime/notification.dto';
import { SignalRService } from '../../../core/services/signalr/signalr-service';
import { AuthService } from '../../../core/services/data/auth-service';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-notifications',
  imports: [DatePipe, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'relative block',
    '(document:click)': 'outside($event)',
    '(keydown.escape)': 'open.set(false)',
  },
  template: `<button
      class="icon-button relative"
      type="button"
      aria-label="Notifications"
      [attr.aria-expanded]="open()"
      (click)="open.update(toggle)"
    >
      <app-icon name="notifications" [size]="20" />
      @if (items().length) {
        <span
          class="absolute top-1 right-1 flex h-4 min-w-4 items-center justify-center rounded-full bg-ios-blue px-1 text-[10px] font-semibold text-white"
        >
          {{ items().length }}
        </span>
      }
    </button>
    @if (open()) {
      <div
        class="absolute top-12 z-50 w-[min(20rem,calc(100vw-2rem))] overflow-hidden rounded-card border border-borderSubtle bg-surface-card shadow-xl"
        [class.left-0]="align() === 'left'"
        [class.right-0]="align() === 'right'"
      >
        <div class="flex items-center justify-between border-b glass-divider px-4 py-3">
          <span class="text-sm font-semibold text-on-surface">Notifications</span>
          <button
            type="button"
            class="icon-button h-8 w-8"
            (click)="open.set(false)"
            aria-label="Close notifications"
          >
            <app-icon name="close" [size]="16" />
          </button>
        </div>
        <div class="max-h-80 overflow-y-auto custom-scrollbar">
          @for (item of items(); track item.id) {
            <article class="border-b glass-divider px-4 py-3 last:border-b-0">
              <h3 class="text-sm font-semibold text-on-surface">{{ item.title }}</h3>
              <p class="mt-1 text-body-sm text-text-secondary">{{ item.message }}</p>
              <p class="mt-1.5 text-xs text-text-muted">
                {{ item.createdAt | date: 'short' }}
              </p>
            </article>
          } @empty {
            <p class="p-6 text-center text-body-sm text-text-secondary">You're all caught up.</p>
          }
        </div>
      </div>
    }`,
})
export class NotificationsComponent {
  readonly align = input<'left' | 'right'>('right');
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly hub = inject(SignalRService);
  private readonly auth = inject(AuthService);
  protected readonly items = signal<NotificationDTO[]>([]);
  protected readonly open = signal(false);
  protected readonly toggle = (value: boolean) => !value;

  constructor() {
    this.hub.notifications$
      .pipe(takeUntilDestroyed())
      .subscribe((item) =>
        this.items.update((items) =>
          [item, ...items.filter((value) => value.id !== item.id)].slice(0, 30),
        ),
      );
    effect(() => {
      if (!this.auth.user()) {
        this.items.set([]);
        this.open.set(false);
      }
    });
  }

  protected outside(event: Event): void {
    if (this.open() && !this.host.nativeElement.contains(event.target as Node)) this.open.set(false);
  }
}
