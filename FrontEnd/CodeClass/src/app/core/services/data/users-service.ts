import { Injectable, inject } from '@angular/core';
import { UsersApiService } from '../api/users-api-service';
import { ResourceState } from '../../Utilities/resource-state';
import { SignupDTO } from '../../DTO/auth/signup.dto';
import { UserLookupDTO } from '../../DTO/auth/user-lookup.dto';

@Injectable({ providedIn: 'root' })
export class UsersService extends ResourceState<UserLookupDTO> {
  private readonly api = inject(UsersApiService);

  search(role: 'Instructor' | 'Student', term = '', page = 1) {
    const filters = { role, search: term.trim() };
    const result = this.listResult((query) => this.api.search(page, query), page, filters);

    return this.loadPage(result, page);
  }

  more(role: 'Instructor' | 'Student', term: string) {
    return this.nextPage((page) => this.search(role, term, page));
  }

  create(request: SignupDTO) {
    return this.write(this.api.create(request), 'Could not create this account.');
  }
}
