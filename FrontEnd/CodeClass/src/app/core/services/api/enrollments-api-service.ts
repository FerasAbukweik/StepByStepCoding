import { UpdateEnrollmentDTO } from '../../DTO/enrollments/update-enrollment.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { EnrollmentDTO } from '../../DTO/enrollments/enrollment.dto';
import { CreatedDTO } from '../../DTO/common/created.dto';
import { PageDTO } from '../../DTO/common/page.dto';

@Injectable({ providedIn: 'root' })
export class EnrollmentsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/enrollments';

  list(sectionId: string, page: number, recordsPerPage: number) {
    return this.http.get<PageDTO<EnrollmentDTO>>(this.url, {
      params: { Page: page, RecordsPerPage: recordsPerPage, sectionId },
    });
  }

  create(sectionId: string, studentId: string) {
    return this.http.post<CreatedDTO>(this.url, { sectionId, studentId });
  }

  update(id: string, request: UpdateEnrollmentDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
