import { DaysEnum } from '../../enums/days.enum';

export interface CreateSectionDTO {
  courseId: string;
  instructorId: string;
  name: string;
  startTime: string;
  days: DaysEnum[];
}
