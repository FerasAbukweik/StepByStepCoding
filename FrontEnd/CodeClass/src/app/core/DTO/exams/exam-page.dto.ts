import { PageDTO } from '../common/page.dto';
import { ExamDTO } from './exam.dto';

export interface ExamPageDTO extends PageDTO<ExamDTO> {
  openExamsCount: number;
}
