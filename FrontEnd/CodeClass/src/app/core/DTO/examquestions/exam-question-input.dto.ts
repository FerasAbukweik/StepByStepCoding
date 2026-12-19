export interface ExamQuestionInputDTO {
  title: string;
  description: string;
  imagePath: string | null;
  maxScore: number;
  displayOrder: number;
}
