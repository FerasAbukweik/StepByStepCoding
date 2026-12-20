import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { CreatedQuestionsDTO } from '../../DTO/examquestions/created-questions.dto';
import { ExamQuestionDTO } from '../../DTO/examquestions/exam-question.dto';
import { CreateExamQuestionsDTO } from '../../DTO/examquestions/create-exam-questions.dto';
import { UpdateExamQuestionDTO } from '../../DTO/examquestions/update-exam-question.dto';
import { PageDTO } from '../../DTO/common/page.dto';

@Injectable({ providedIn: 'root' })
export class ExamQuestionsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/examquestions';

  list(examId: string, page: number, recordsPerPage: number) {
    return this.http.get<PageDTO<ExamQuestionDTO>>(this.url, {
      params: { Page: page, RecordsPerPage: recordsPerPage, examId },
    });
  }

  get(id: string) {
    return this.http.get<ExamQuestionDTO>(`${this.url}/${id}`);
  }

  createQuestions(request: CreateExamQuestionsDTO) {
    return this.http.post<CreatedQuestionsDTO>(this.url, request);
  }

  update(id: string, request: UpdateExamQuestionDTO) {
    return this.http.patch<void>(`${this.url}/${id}`, request);
  }

  remove(id: string, version: string) {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { version } });
  }
}
