import { Filters } from '../../DTO/common/filters';
import { CreateCourseDTO } from '../../DTO/courses/create-course.dto';
import { UpdateCourseDTO } from '../../DTO/courses/update-course.dto';
import { CreatedDTO } from '../../DTO/common/created.dto';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Urls } from '../../constants/urls';
import { CourseDTO } from '../../DTO/courses/course.dto';
import { PageDTO } from '../../DTO/common/page.dto';

@Injectable({ providedIn: 'root' })
export class CoursesApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${Urls.api}/courses`;

  list(page: number, recordsPerPage: number, filters: Filters = {}) {
    const params: Record<string, string | number> = { Page: page, RecordsPerPage: recordsPerPage };
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined) params[key] = value;
    }

    return this.http.get<PageDTO<CourseDTO>>(this.url, { params });
  }

  get(id: string) {
    return this.http.get<CourseDTO>(`${this.url}/${id}`);
  }

  create(request: CreateCourseDTO) {
    return this.http.post<CreatedDTO>(this.url, request);
  }

  update(id: string, request: UpdateCourseDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
