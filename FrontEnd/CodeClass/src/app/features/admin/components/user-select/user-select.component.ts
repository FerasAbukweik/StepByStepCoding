import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { Subscription } from 'rxjs';
import { UserLookupDTO } from '../../../../core/DTO/auth/user-lookup.dto';
import { UserRole } from '../../../../core/enums/user-role';
import { UsersService } from '../../../../core/services/data/users-service';
import { VisibleDirective } from '../../../../shared/directives/visible.directive';

@Component({
  selector: 'app-user-select',
  imports: [VisibleDirective],
  providers: [UsersService],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './user-select.component.html',
  styleUrl: './user-select.component.css',
})
export class UserSelectComponent {
  readonly role = input.required<UserRole.Instructor | UserRole.Student>();
  readonly selectedId = input('');
  readonly selectedName = input('');
  readonly selected = output<string>();

  protected readonly users = inject(UsersService);
  protected readonly open = signal(false);
  private readonly choice = signal<UserLookupDTO | null>(null);
  private request?: Subscription;
  private term = '';

  protected readonly label = computed(() => {
    const id = this.selectedId();
    if (!id) return 'Select an account';

    const user = this.choice();
    if (user?.id === id) return user.fullName;

    return (
      this.users.users().find((item) => item.id === id)?.fullName ||
      this.selectedName() ||
      'Current account'
    );
  });

  protected toggle(): void {
    this.open.update((open) => !open);
  }

  protected search(value: string): void {
    this.term = value.trim();
    this.request?.unsubscribe();
    this.users.reset();
    this.open.set(true);
    this.loadMore();
  }

  protected loadMore(): void {
    if (this.users.loading() || !this.users.hasMore()) return;
    this.request = this.users.loadMore(this.role(), this.term).subscribe();
  }

  protected choose(user: UserLookupDTO | null): void {
    this.choice.set(user);
    this.selected.emit(user?.id ?? '');
    this.open.set(false);
  }
}
