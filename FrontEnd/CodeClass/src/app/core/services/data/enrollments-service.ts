import { UpdateEnrollmentDTO } from '../../DTO/enrollments/update-enrollment.dto';
import { Injectable, inject } from '@angular/core';
import { EnrollmentsApiService } from '../api/enrollments-api-service';
import { ResourceState } from '../../Utilities/resource-state';
import { EnrollmentDTO } from '../../DTO/enrollments/enrollment.dto';

@Injectable({ providedIn: 'root' })
export class EnrollmentsService extends ResourceState<EnrollmentDTO> {
  private readonly api = inject(EnrollmentsApiService);

  list(sectionId: string, page = 1) {
    return this.listResult((filters) => this.api.list(filters.sectionId, page), page, {
      sectionId,
    });
  }

  load(sectionId: string, page = 1) {
    return this.loadPage(this.list(sectionId, page), page);
  }

  create(sectionId: string, studentId: string) {
    return this.write(this.api.create(sectionId, studentId), 'Could not enroll this student.');
  }

  update(id: string, request: UpdateEnrollmentDTO) {
    return this.write(this.api.update(id, request), 'Could not update this enrollment.');
  }

  remove(id: string, version: string) {
    return this.write(this.api.remove(id, version), 'Could not remove this enrollment.');
  }
}
