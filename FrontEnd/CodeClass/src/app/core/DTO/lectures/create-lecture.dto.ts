export interface CreateLectureDTO {
  fileName?: string;
  language?: number;
  sectionId: string;
  title: string;
  scheduledStart: string;
}
