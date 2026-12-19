import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { UserLookupDTO } from '../../../core/DTO/auth/user-lookup.dto';
import { UsersService } from '../../../core/services/data/users-service';
import { ToastService } from '../../../core/services/local/toast-service';
import { catchErrorToast } from '../../../core/Utilities/catch-error-toast';
import { VisibleDirective } from '../../directives/visible.directive';

@Component({
  selector: 'app-user-select',
  imports: [VisibleDirective],
  providers: [UsersService],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './user-select.component.html',
})
export class UserSelectComponent {
  readonly role = input.required<'Instructor' | 'Student'>();
  readonly selectedId = input('');
  readonly selectedName = input('');
  readonly selected = output<string>();

  protected readonly users = inject(UsersService);
  protected readonly open = signal(false);
  private readonly toast = inject(ToastService);
  private readonly choice = signal<UserLookupDTO | null>(null);
  private term = '';

  protected readonly label = computed(() => {
    const id = this.selectedId();
    if (!id) return 'Select an account';

    const user = this.choice();
    if (user?.id === id) return user.fullName;

    return (
      this.users.loadedItems().find((item) => item.id === id)?.fullName ||
      this.selectedName() ||
      'Current account'
    );
  });

  protected toggle(): void {
    this.open.update((open) => !open);
    if (this.open() && !this.users.items().size && !this.users.loading()) this.search(this.term);
  }

  protected search(value: string): void {
    this.term = value.trim();
    this.users.reset();
    this.open.set(true);

    this.users
      .search(this.role(), this.term)
      .pipe(catchErrorToast('Could not find matching accounts.', this.toast))
      .subscribe();
  }

  protected more(): void {
    this.users.more(this.role(), this.term).subscribe();
  }

  protected choose(user: UserLookupDTO | null): void {
    this.choice.set(user);
    this.selected.emit(user?.id ?? '');
    this.open.set(false);
  }
}
