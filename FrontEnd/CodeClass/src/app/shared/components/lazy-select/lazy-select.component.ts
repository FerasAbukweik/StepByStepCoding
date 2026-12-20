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
  imports: [VisibleDirective],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'relative block',
    '(document:click)': 'outside($event)',
    '(keydown.escape)': 'open.set(false)',
  },
  template: `
    <button
      type="button"
      class="form-input mt-2 flex w-full items-center justify-between gap-2 text-left"
      [class.border-statusError]="invalid()"
      [disabled]="disabled()"
      [attr.aria-expanded]="open()"
      [attr.aria-label]="ariaLabel() || null"
      (click)="open.update(toggle)"
    >
      <span class="truncate" [class.text-textMuted]="!selectedLabel()">
        {{ selectedLabel() || placeholder() }}
      </span>
      <span aria-hidden="true">{{ open() ? '▴' : '▾' }}</span>
    </button>

    @if (open()) {
      <div
        class="absolute inset-x-0 z-50 mt-1 max-h-60 overflow-y-auto shadow-lg overscroll-contain rounded border border-borderPrimary bg-surface text-sm"
        role="listbox"
        [attr.aria-busy]="loading()"
      >
        @if (emptyLabel() !== null) {
          <button
            type="button"
            role="option"
            class="block w-full px-3 py-2 text-left text-textSecondary hover:bg-surfaceHover aria-selected:bg-accentSelectedBg"
            [attr.aria-selected]="!value()"
            (click)="choose('')"
          >
            {{ emptyLabel() }}
          </button>
        }
        @for (option of options(); track option.id) {
          <button
            type="button"
            role="option"
            class="block w-full truncate px-3 py-2 text-left hover:bg-surfaceHover aria-selected:bg-accentSelectedBg"
            [attr.aria-selected]="option.id === value()"
            (click)="choose(option.id)"
          >
            {{ option.label }}
          </button>
        }
        @if (error()) {
          <p class="p-3 text-statusError" role="alert">{{ error() }}</p>
          <button type="button" class="w-full p-2 text-accentBlue" (click)="more.emit()">
            Retry
          </button>
        } @else if (loading()) {
          <p class="p-3 text-textMuted" role="status">Loading…</p>
        } @else if (hasMore()) {
          <div appVisible (appVisible)="more.emit()" class="h-6" aria-hidden="true"></div>
        } @else if (!options().length) {
          <p class="p-3 text-textMuted" role="status">Nothing to choose from.</p>
        }
      </div>
    }
  `,
})
export class LazySelectComponent {
  readonly options = input.required<SelectOption[]>();
  readonly value = input('');
  readonly placeholder = input('Select');
  /** Adds a first option with an empty id, such as "All sections". Leave unset for none. */
  readonly emptyLabel = input<string | null>(null);
  /** Shown when the chosen id is not among the options loaded so far. */
  readonly fallbackLabel = input('Selected item');
  readonly hasMore = input(false);
  readonly loading = input(false);
  readonly error = input('');
  readonly invalid = input(false);
  readonly disabled = input(false);
  readonly ariaLabel = input('');

  readonly chosen = output<string>();
  /** Asks for the next page. Emitted when the end of the list becomes visible. */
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
