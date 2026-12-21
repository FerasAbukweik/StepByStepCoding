import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { DialogComponent } from '../dialog/dialog.component';

@Component({
  selector: 'app-confirm-dialog',
  imports: [DialogComponent],
  styleUrl: './confirm-dialog.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<app-dialog [heading]="heading()" [busy]="busy()" (closed)="closed.emit()">
    <p class="text-body-md text-text-secondary">{{ message() }}</p>
    @if (error()) {
      <p class="mt-4 rounded-control bg-error-tint px-4 py-3 text-sm text-error" role="alert">
        {{ error() }}
      </p>
    }
    <div class="mt-6 flex flex-wrap justify-end gap-3">
      <button type="button" class="button-secondary" [disabled]="busy()" (click)="closed.emit()">
        Cancel
      </button>
      <button
        type="button"
        [class]="danger() ? 'button-danger' : 'button-primary'"
        [disabled]="busy()"
        (click)="confirmed.emit()"
      >
        {{ busy() ? 'Please wait…' : label() }}
      </button>
    </div>
  </app-dialog>`,
})
export class ConfirmDialogComponent {
  readonly heading = input.required<string>();
  readonly message = input.required<string>();
  readonly label = input('Confirm');
  readonly error = input('');
  readonly busy = input(false);
  readonly danger = input(false);
  readonly closed = output<void>();
  readonly confirmed = output<void>();
}
