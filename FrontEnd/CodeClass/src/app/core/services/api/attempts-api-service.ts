import { VersionDTO } from '../../DTO/common/version.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { CreatedDTO } from '../../DTO/common/created.dto';
import { ExamAttemptDTO } from '../../DTO/examattempts/exam-attempt.dto';
import { PageDTO } from '../../DTO/common/page.dto';

@Injectable({ providedIn: 'root' })
export class AttemptsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/examattempts';

  list(examId: string | undefined, page: number, recordsPerPage: number) {
    return this.http.get<PageDTO<ExamAttemptDTO>>(this.url, {
      params: { Page: page, RecordsPerPage: recordsPerPage, ...(examId ? { examId } : {}) },
    });
  }

  get(id: string) {
    return this.http.get<ExamAttemptDTO>(`${this.url}/${id}`);
  }

  start(examId: string) {
    return this.http.post<CreatedDTO>(this.url, { examId });
  }

  finish(id: string, version: string) {
    return this.http.post<void>(`${this.url}/${id}/finish`, { version } satisfies VersionDTO);
  }
}
