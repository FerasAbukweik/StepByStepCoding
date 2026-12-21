import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { VisibleDirective } from '../../directives/visible.directive';
import { IconComponent } from '../icon/icon.component';

export interface SelectOption {
  id: string;
  label: string;
}

/**
 * A dropdown that loads its next page by itself when the end of the list scrolls into view.
 * It never loads anything until it is opened, and it has no "load more" button.
 */
@Component({
  selector: 'app-lazy-select',
  imports: [VisibleDirective, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'relative block',
    '[class.z-50]': 'open()',
    '(document:click)': 'outside($event)',
    '(keydown.escape)': 'open.set(false)',
  },
  template: `
    <button
      type="button"
      class="form-input mt-2 flex w-full items-center justify-between gap-2 bg-surface-card text-left"
      [class.has-error]="invalid()"
      [disabled]="disabled()"
      [attr.aria-expanded]="open()"
      [attr.aria-label]="ariaLabel() || null"
      (click)="open.update(toggle)"
    >
      <span class="truncate" [class.text-text-muted]="!selectedLabel()">
        {{ selectedLabel() || placeholder() }}
      </span>
      <app-icon
        name="expand_more"
        [size]="18"
        class="text-text-muted transition-transform"
        [class.rotate-180]="open()"
      />
    </button>

    @if (open()) {
      <div
        class="absolute inset-x-0 z-50 mt-2 max-h-64 overflow-y-auto overscroll-contain rounded-control border border-borderPrimary bg-surface-card p-1.5 text-sm shadow-lg custom-scrollbar"
        role="listbox"
        [attr.aria-busy]="loading()"
      >
        @if (emptyLabel() !== null) {
          <button
            type="button"
            role="option"
            class="flex w-full items-center justify-between rounded-sm px-3 py-2 text-left text-text-secondary transition-colors hover:bg-ios-blue-tint/50 aria-selected:bg-ios-blue-tint aria-selected:text-ios-blue-hover"
            [attr.aria-selected]="!value()"
            (click)="choose('')"
          >
            <span class="truncate">{{ emptyLabel() }}</span>
            @if (!value()) {
              <app-icon name="check" [size]="16" />
            }
          </button>
        }
        @for (option of options(); track option.id) {
          <button
            type="button"
            role="option"
            class="flex w-full items-center justify-between rounded-sm px-3 py-2 text-left text-on-surface transition-colors hover:bg-ios-blue-tint/50 aria-selected:bg-ios-blue-tint aria-selected:text-ios-blue-hover"
            [attr.aria-selected]="option.id === value()"
            (click)="choose(option.id)"
          >
            <span class="truncate">{{ option.label }}</span>
            @if (option.id === value()) {
              <app-icon name="check" [size]="16" />
            }
          </button>
        }
        @if (error()) {
          <p class="px-3 py-2 text-error" role="alert">{{ error() }}</p>
          <button
            type="button"
            class="w-full rounded-sm px-3 py-2 text-center font-medium text-ios-blue-hover hover:bg-ios-blue-tint/50"
            (click)="more.emit()"
          >
            Retry
          </button>
        } @else if (loading()) {
          <p class="px-3 py-2 text-text-muted" role="status">Loading…</p>
        } @else if (hasMore()) {
          <div appVisible (appVisible)="more.emit()" class="h-6" aria-hidden="true"></div>
        } @else if (!options().length) {
          <p class="px-3 py-2 text-text-muted" role="status">Nothing to choose from.</p>
        }
      </div>
    }
  `,
})
export class LazySelectComponent {
  readonly options = input.required<SelectOption[]>();
  readonly value = input('');
  readonly placeholder = input('Select');
  readonly emptyLabel = input<string | null>(null);
  readonly fallbackLabel = input('Selected item');
  readonly hasMore = input(false);
  readonly loading = input(false);
  readonly error = input('');
  readonly invalid = input(false);
  readonly disabled = input(false);
  readonly ariaLabel = input('');

  readonly chosen = output<string>();
  readonly more = output<void>();

  protected readonly open = signal(false);
  protected readonly toggle = (open: boolean) => !open;
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);

  protected readonly selectedLabel = computed(() => {
    const id = this.value();
    if (!id) return this.emptyLabel() ?? '';
    return this.options().find((option) => option.id === id)?.label ?? this.fallbackLabel();
  });

  protected choose(id: string): void {
    this.open.set(false);
    this.chosen.emit(id);
  }

  protected outside(event: Event): void {
    if (this.open() && !this.host.nativeElement.contains(event.target as Node)) this.open.set(false);
  }
}
