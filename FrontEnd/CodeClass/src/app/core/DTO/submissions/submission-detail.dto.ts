import { SubmissionListDTO } from './submission-list.dto';

export interface SubmissionDetailDTO extends SubmissionListDTO {
  submittedCode: string;
  feedback: string | null;
}
