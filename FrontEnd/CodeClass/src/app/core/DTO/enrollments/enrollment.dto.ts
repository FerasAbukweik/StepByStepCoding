import { EnrollmentStatus } from '../../enums/enrollment-status';

export interface EnrollmentDTO {
  id: string;
  version: string;
  sectionId: string;
  studentId: string;
  studentName: string;
  status: EnrollmentStatus;
}
