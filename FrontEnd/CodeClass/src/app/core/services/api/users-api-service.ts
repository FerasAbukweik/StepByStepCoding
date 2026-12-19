import { SignupDTO } from '../../DTO/auth/signup.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { PageDTO } from '../../DTO/common/page.dto';
import { UserLookupDTO } from '../../DTO/auth/user-lookup.dto';

@Injectable({ providedIn: 'root' })
export class UsersApiService {
  private readonly http = inject(HttpClient);

  search(page: number, filters: { role: 'Instructor' | 'Student'; search: string }) {
    return this.http.get<PageDTO<UserLookupDTO>>('/api/users', {
      params: { ...filters, page, pageSize: 20 },
    });
  }

  create(request: SignupDTO) {
    return this.http.post<void>('/api/auth/signup', request);
  }
}
