import { AttemptStatus } from '../../enums/attempt-status';

export interface ExamAttemptDTO {
  id: string;
  version: string;
  examId: string;
  studentId: string;
  studentName: string;
  startedAt: string;
  expiresAt: string;
  status: AttemptStatus;
  mark: number | null;
  submissionsCount: number;
  gradedCount: number;
}
