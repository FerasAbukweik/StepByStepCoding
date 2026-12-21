import { ChangeDetectionStrategy, Component, inject, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/data/auth-service';
import { IconComponent } from '../icon/icon.component';
import { NotificationsComponent } from '../notifications/notifications.component';
import { UserAvatarComponent } from '../user-avatar/user-avatar.component';

@Component({
  selector: 'app-topbar',
  imports: [RouterLink, IconComponent, NotificationsComponent, UserAvatarComponent],
  templateUrl: './topbar.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopbarComponent {
  readonly menu = output<void>();
  protected readonly auth = inject(AuthService);
}
