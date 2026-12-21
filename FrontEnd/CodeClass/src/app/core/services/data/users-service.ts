import { Injectable, computed, inject, signal } from '@angular/core';
import { EMPTY, tap } from 'rxjs';
import { nextPage } from '../../utils/next-page';
import { SignupDTO } from '../../DTO/auth/signup.dto';
import { UserLookupDTO } from '../../DTO/auth/user-lookup.dto';
import { catchErrorToast } from '../../Utilities/catch-error-toast';
import { trackRequest } from '../../Utilities/track-request';
import { UsersApiService } from '../api/users-api-service';
import { ToastService } from '../local/toast-service';
import { UserRole } from '../../enums/user-role';

type SelectableRole = UserRole.Instructor | UserRole.Student;

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly api = inject(UsersApiService);
  private readonly toast = inject(ToastService);

  private readonly pageSize = 20;

  readonly users = signal<UserLookupDTO[]>([]);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly hasMore = computed(() => !this.loaded() || this.users().length < this.total());
  readonly loading = signal(false);
  readonly error = signal('');
  readonly saving = signal(false);
  readonly actionError = signal('');

  reset(): void {
    this.users.set([]);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
    this.actionError.set('');
  }

  loadMore(role: SelectableRole, term = '') {
    if (this.loading() || !this.hasMore()) return EMPTY;

    const page = nextPage(this.users().length, this.pageSize);
    return this.api.search(page, this.pageSize, { role, search: term.trim() }).pipe(
      tap((result) => {
        this.users.update((items) => [...items, ...result.items]);
        this.total.set(result.allItemsCount);
        this.loaded.set(true);
      }),
      trackRequest(this.loading, this.error),
      catchErrorToast('Could not load accounts.', this.toast),
    );
  }

  create(request: SignupDTO) {
    return this.api
      .create(request)
      .pipe(
        trackRequest(this.saving, this.actionError),
        catchErrorToast('Could not create this account.', this.toast),
      );
  }
}
