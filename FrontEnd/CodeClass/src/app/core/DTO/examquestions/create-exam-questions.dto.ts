import { ExamQuestionInputDTO } from './exam-question-input.dto';

export interface CreateExamQuestionsDTO {
  examId: string;
  questions: ExamQuestionInputDTO[];
}
