import { ChangeDetectionStrategy, Component, DestroyRef, inject, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/services/data/auth-service';
import { SignalRService } from '../../../core/services/signalr/signalr-service';
import { IconComponent } from '../icon/icon.component';
import { NotificationsComponent } from '../notifications/notifications.component';
import { UserAvatarComponent } from '../user-avatar/user-avatar.component';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, IconComponent, NotificationsComponent, UserAvatarComponent],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css',
  host: { class: 'block h-full' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SidebarComponent {
  readonly chosen = output<void>();
  protected readonly auth = inject(AuthService);
  protected readonly hub = inject(SignalRService);
  protected readonly signingOut = signal(false);
  private readonly destroy = inject(DestroyRef);

  logout(): void {
    if (this.signingOut()) return;
    this.signingOut.set(true);
    this.auth
      .logout()
      .pipe(
        finalize(() => this.signingOut.set(false)),
        takeUntilDestroyed(this.destroy),
      )
      .subscribe();
  }
}
