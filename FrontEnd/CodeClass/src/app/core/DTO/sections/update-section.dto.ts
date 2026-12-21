import { DaysEnum } from '../../enums/days.enum';

export interface UpdateSectionDTO {
  version: string;
  instructorId?: string;
  name?: string;
  startTime?: string;
  days?: DaysEnum[];
}
