import { ExamQuestionInputDTO } from './exam-question-input.dto';

export interface UpdateExamQuestionDTO extends Partial<ExamQuestionInputDTO> {
  examId: string;
  version: string;
}
