import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  input,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { EnrollmentsService } from '../../../../core/services/data/enrollments-service';
import { ToastService } from '../../../../core/services/local/toast-service';
import { EnrollmentDTO } from '../../../../core/DTO/enrollments/enrollment.dto';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { IconComponent } from '../../../../shared/components/icon/icon.component';
import { StatePanelComponent } from '../../../../shared/components/state-panel/state-panel.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { UserAvatarComponent } from '../../../../shared/components/user-avatar/user-avatar.component';
import { DialogComponent } from '../../../../shared/components/dialog/dialog.component';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { UserSelectComponent } from '../user-select/user-select.component';
import { VisibleDirective } from '../../../../shared/directives/visible.directive';
import { UserRole } from '../../../../core/enums/user-role';

@Component({
  selector: 'app-roster',
  imports: [
    RouterLink,
    EmptyStateComponent,
    IconComponent,
    StatePanelComponent,
    StatusBadgeComponent,
    UserAvatarComponent,
    DialogComponent,
    ConfirmDialogComponent,
    UserSelectComponent,
    VisibleDirective,
  ],
  templateUrl: './roster.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RosterComponent {
  protected readonly UserRole = UserRole;
  readonly sectionId = input.required<string>();
  protected readonly service = inject(EnrollmentsService);
  protected readonly adding = signal(false);
  protected readonly studentId = signal('');
  protected readonly removing = signal<EnrollmentDTO | null>(null);
  private readonly toast = inject(ToastService);
  private readonly destroy = inject(DestroyRef);

  reload(): void {
    this.service.reset();
  }

  loadMore(): void {
    this.service.loadMore(this.sectionId()).pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  add(): void {
    if (!this.studentId() || this.service.saving()) return;
    this.service
      .create(this.sectionId(), this.studentId())
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.toast.success('Student enrolled.');
        this.adding.set(false);
        this.studentId.set('');
        this.reload();
      });
  }

  toggle(item: EnrollmentDTO): void {
    this.service
      .update(item.id, { version: item.version, active: item.status !== 1 })
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.toast.success('Enrollment updated.');
        this.reload();
      });
  }

  remove(): void {
    const item = this.removing();
    if (!item || this.service.saving()) return;
    this.service
      .remove(item.id, item.version)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.toast.success('Enrollment removed.');
        this.removing.set(null);
        this.reload();
      });
  }
}
