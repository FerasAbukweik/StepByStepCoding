import { Filters } from '../../DTO/common/filters';
import { VersionDTO } from '../../DTO/common/version.dto';
import { UpdateLectureDTO } from '../../DTO/lectures/update-lecture.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Urls } from '../../constants/urls';
import { LectureDTO } from '../../DTO/lectures/lecture.dto';
import { PageDTO } from '../../DTO/common/page.dto';
import { CreateLectureDTO } from '../../DTO/lectures/create-lecture.dto';
import { CreatedDTO } from '../../DTO/common/created.dto';

@Injectable({ providedIn: 'root' })
export class LecturesApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${Urls.api}/lectures`;

  list(page: number, recordsPerPage: number, filters: Filters = {}) {
    const params: Record<string, string | number> = { Page: page, RecordsPerPage: recordsPerPage };
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined) params[key] = value;
    }

    return this.http.get<PageDTO<LectureDTO>>(this.url, { params });
  }

  get(id: string) {
    return this.http.get<LectureDTO>(`${this.url}/${id}`);
  }

  create(request: CreateLectureDTO) {
    return this.http.post<CreatedDTO>(this.url, request);
  }

  start(id: string, version: string) {
    return this.http.post<void>(`${this.url}/${id}/start`, { version } satisfies VersionDTO);
  }

  end(id: string, version: string) {
    return this.http.post<void>(`${this.url}/${id}/end`, { version } satisfies VersionDTO);
  }
  update(id: string, request: UpdateLectureDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
