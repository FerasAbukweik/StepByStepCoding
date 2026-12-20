import { Filters } from '../../DTO/common/filters';
import { CreateSectionDTO } from '../../DTO/sections/create-section.dto';
import { UpdateSectionDTO } from '../../DTO/sections/update-section.dto';
import { CreatedDTO } from '../../DTO/common/created.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Urls } from '../../constants/urls';
import { SectionDTO } from '../../DTO/sections/section.dto';
import { PageDTO } from '../../DTO/common/page.dto';

@Injectable({ providedIn: 'root' })
export class SectionsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${Urls.api}/sections`;

  list(page: number, recordsPerPage: number, filters: Filters = {}) {
    const params: Record<string, string | number> = { Page: page, RecordsPerPage: recordsPerPage };
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined) params[key] = value;
    }

    return this.http.get<PageDTO<SectionDTO>>(this.url, { params });
  }

  get(id: string) {
    return this.http.get<SectionDTO>(`${this.url}/${id}`);
  }

  create(request: CreateSectionDTO) {
    return this.http.post<CreatedDTO>(this.url, request);
  }

  update(id: string, request: UpdateSectionDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
