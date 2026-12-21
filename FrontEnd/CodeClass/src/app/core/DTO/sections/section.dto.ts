import { DaysEnum } from '../../enums/days.enum';

export interface SectionDTO {
  id: string;
  version: string;
  courseId: string;
  instructorId: string;
  name: string;
  startTime: string;
  days: DaysEnum[];
  courseName: string;
  instructorName: string;
  hasLiveLecture: boolean;
}
