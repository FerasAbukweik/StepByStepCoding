import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SectionDTO } from '../../../core/DTO/sections/section.dto';
import { formatDays, formatTimeOnly } from '../../../core/enums/days.enum';
import { IconComponent } from '../icon/icon.component';
import { StatusBadgeComponent } from '../status-badge/status-badge.component';
import { AvatarTone, UserAvatarComponent } from '../user-avatar/user-avatar.component';

@Component({
  selector: 'app-section-card',
  imports: [RouterLink, IconComponent, StatusBadgeComponent, UserAvatarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `@if (layout() === 'row') {
      <article
        class="glass-interactive flex flex-col justify-between gap-4 rounded-card px-6 py-4 sm:flex-row sm:items-center"
      >
        <a
          [routerLink]="['/courses', section().id]"
          class="flex min-w-0 flex-1 flex-col gap-1 focus-visible:outline-none"
        >
          <div class="flex flex-wrap items-center gap-2.5">
            <h3 class="text-base font-semibold text-on-surface">
              {{ section().courseName || section().name }}
            </h3>
            @if (live()) {
              <app-status-badge tone="live">Live</app-status-badge>
            }
          </div>
          <p class="text-body-sm text-text-secondary">
            {{ section().name }}
            @if (scheduleLabel()) {
              · <span class="tabular-nums">{{ scheduleLabel() }}</span>
            }
          </p>
        </a>

        <div class="flex flex-wrap items-center justify-between gap-4 sm:justify-end">
          <div class="flex items-center gap-2.5">
            <app-user-avatar
              [name]="section().instructorName || 'Instructor'"
              size="sm"
              [tone]="avatarTone()"
            />
            <span class="text-body-sm text-text-secondary">
              {{ section().instructorName || 'Instructor' }}
            </span>
          </div>

          @if (manage()) {
            <div class="flex shrink-0 items-center gap-2">
              <button type="button" class="button-secondary" (click)="edit.emit(section())">
                Edit
              </button>
              <button
                type="button"
                class="icon-button text-error"
                aria-label="Delete section"
                (click)="remove.emit(section())"
              >
                <app-icon name="delete" [size]="16" />
              </button>
            </div>
          } @else {
            <a
              [routerLink]="['/courses', section().id]"
              class="inline-flex items-center text-text-muted transition-colors hover:text-ios-blue-hover"
              aria-label="Open section"
            >
              <app-icon name="chevron_right" [size]="18" />
            </a>
          }
        </div>
      </article>
    } @else {
      <article
        class="glass-interactive flex h-full flex-col justify-between gap-5 rounded-card p-6"
      >
        <a [routerLink]="['/courses', section().id]" class="flex flex-col gap-1.5 focus-visible:outline-none">
          <div class="flex items-start justify-between gap-3">
            <h3 class="text-headline-md font-semibold text-on-surface">
              {{ section().courseName || section().name }}
            </h3>
            @if (live()) {
              <app-status-badge tone="live">Live</app-status-badge>
            }
          </div>
          <p class="text-body-sm text-text-secondary">
            {{ section().name }}
            @if (scheduleLabel()) {
              · <span class="tabular-nums">{{ scheduleLabel() }}</span>
            }
          </p>
        </a>

        <div class="flex items-center justify-between gap-3 pt-2 border-t glass-divider">
          <div class="flex min-w-0 items-center gap-2.5">
            <app-user-avatar
              [name]="section().instructorName || 'Instructor'"
              size="sm"
              [tone]="avatarTone()"
            />
            <span class="truncate text-body-sm text-text-secondary">
              {{ section().instructorName || 'Instructor' }}
            </span>
          </div>

          @if (manage()) {
            <div class="flex shrink-0 items-center gap-1">
              <button
                type="button"
                class="icon-button"
                aria-label="Edit section"
                (click)="edit.emit(section())"
              >
                <app-icon name="edit" [size]="16" />
              </button>
              <button
                type="button"
                class="icon-button text-error"
                aria-label="Delete section"
                (click)="remove.emit(section())"
              >
                <app-icon name="delete" [size]="16" />
              </button>
            </div>
          } @else {
            <a
              [routerLink]="['/courses', section().id]"
              class="inline-flex items-center gap-1 text-sm font-medium text-ios-blue-hover"
              aria-label="Open section"
            >
              <app-icon name="chevron_right" [size]="18" />
            </a>
          }
        </div>
      </article>
    }`,
})
export class SectionCardComponent {
  readonly section = input.required<SectionDTO>();
  readonly layout = input<'grid' | 'row'>('grid');
  readonly live = input(false);
  readonly manage = input(false);
  readonly index = input(0);
  readonly edit = output<SectionDTO>();
  readonly remove = output<SectionDTO>();

  protected readonly scheduleLabel = computed(() => {
    const days = formatDays(this.section().days);
    const time = formatTimeOnly(this.section().startTime);
    if (days && time) return `${days} · ${time}`;
    return days || time;
  });

  protected readonly avatarTone = computed<AvatarTone>(() => {
    const tones: AvatarTone[] = ['blue', 'success', 'warning'];
    return tones[this.index() % tones.length];
  });
}
