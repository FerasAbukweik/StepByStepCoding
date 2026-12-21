import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ToastService } from '../../../core/services/local/toast-service';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-toasts',
  imports: [IconComponent],
  templateUrl: './toast.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ToastComponent {
  protected readonly service = inject(ToastService);
}
