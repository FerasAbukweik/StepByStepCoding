import { Filters } from '../../DTO/common/filters';
import { VersionDTO } from '../../DTO/common/version.dto';
import { CreateExamDTO } from '../../DTO/exams/create-exam.dto';
import { UpdateExamDTO } from '../../DTO/exams/update-exam.dto';
import { CreatedDTO } from '../../DTO/common/created.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Urls } from '../../constants/urls';
import { ExamDTO } from '../../DTO/exams/exam.dto';
import { ExamPageDTO } from '../../DTO/exams/exam-page.dto';

@Injectable({ providedIn: 'root' })
export class ExamsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${Urls.api}/exams`;

  list(page: number, recordsPerPage: number, filters: Filters = {}) {
    const params: Record<string, string | number> = { Page: page, RecordsPerPage: recordsPerPage };
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined) params[key] = value;
    }

    return this.http.get<ExamPageDTO>(this.url, { params });
  }

  get(id: string) {
    return this.http.get<ExamDTO>(`${this.url}/${id}`);
  }

  create(request: CreateExamDTO) {
    return this.http.post<CreatedDTO>(this.url, request);
  }

  update(id: string, request: UpdateExamDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  publish(id: string, version: string) {
    return this.http.post<void>(`${this.url}/${id}/publish`, { version } satisfies VersionDTO);
  }

  close(id: string, version: string) {
    return this.http.post<void>(`${this.url}/${id}/close`, { version } satisfies VersionDTO);
  }
  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
