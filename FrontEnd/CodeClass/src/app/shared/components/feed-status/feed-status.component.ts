import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { VisibleDirective } from '../../directives/visible.directive';
import { StatePanelComponent } from '../state-panel/state-panel.component';

@Component({
  selector: 'app-feed-status',
  imports: [StatePanelComponent, VisibleDirective],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `@if (error()) {
      <app-state-panel [message]="error()" (retry)="loadMore.emit()" />
    } @else if (loading()) {
      <app-state-panel [loading]="true" />
    } @else if (hasMore()) {
      <div appVisible (appVisible)="loadMore.emit()" class="py-2 text-center">
        <button
          type="button"
          class="text-sm font-medium text-ios-blue-hover"
          (click)="loadMore.emit()"
        >
          {{ label() }}
        </button>
      </div>
    }`,
})
export class FeedStatusComponent {
  readonly loading = input(false);
  readonly error = input('');
  readonly hasMore = input(false);
  readonly label = input('Load more');
  readonly loadMore = output<void>();
}
