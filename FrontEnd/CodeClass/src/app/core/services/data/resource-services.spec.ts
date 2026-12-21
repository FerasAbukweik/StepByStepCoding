import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { CoursesService } from './courses-service';
import { ExamsService } from './exams-service';
import { ExamQuestionsService } from './exam-questions-service';
import { SubmissionsService } from './submissions-service';
import { SectionsService } from './sections-service';
import { ToastService } from '../local/toast-service';

describe('Resource data services', () => {
  let courses: CoursesService;
  let sections: SectionsService;
  let requests: HttpTestingController;
  const toast = { error: vi.fn(), success: vi.fn() };

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: ToastService, useValue: toast },
      ],
    });
    courses = TestBed.inject(CoursesService);
    sections = TestBed.inject(SectionsService);
    requests = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    requests.verify();
    TestBed.resetTestingModule();
    vi.useRealTimers();
    vi.clearAllMocks();
  });

  it('keeps course and section records, pagination and loading state separate', () => {
    courses.loadMore().subscribe();
    sections.loadMore({ courseId: 'course' }).subscribe();
    expect(courses.loading()).toBe(true);
    const courseRequest = requests.expectOne((request) => request.url === '/api/courses');
    expect(courseRequest.request.params.get('Page')).toBe('1');
    expect(courseRequest.request.params.get('RecordsPerPage')).toBe('20');
    courseRequest.flush({
      items: [{ id: 'course', version: 'v1', name: 'Programming' }],
      allItemsCount: 25,
    });
    expect(courses.loading()).toBe(false);
    expect(sections.loading()).toBe(true);
    requests
      .expectOne((request) => request.url === '/api/sections')
      .flush({
        items: [
          {
            id: 'section',
            version: 'v1',
            courseId: 'course',
            name: 'A',
            courseName: 'Programming',
            instructorId: 'teacher',
            instructorName: 'Instructor',
          },
        ],
        allItemsCount: 1,
      });
    expect(courses.courses()[0].name).toBe('Programming');
    expect(courses.total()).toBe(25);
    expect(sections.sections()[0].name).toBe('A');
    expect(sections.sections()[0].courseName).toBe('Programming');
  });

  it('loads one question page and only requests the next page explicitly', () => {
    const questions = TestBed.inject(ExamQuestionsService);
    const firstPage = Array.from({ length: 20 }, (_, i) => ({
      id: `q${i + 1}`,
      examId: 'exam',
      title: `Question ${i + 1}`,
    }));
    questions.loadMore('exam').subscribe();
    const first = requests.expectOne((request) => request.url === '/api/examquestions');
    expect(first.request.params.get('Page')).toBe('1');
    expect(first.request.params.get('RecordsPerPage')).toBe('20');
    first.flush({ items: firstPage, allItemsCount: 25 });
    expect(questions.hasMore()).toBe(true);
    requests.expectNone((request) => request.url === '/api/examquestions');

    questions.loadMore('exam').subscribe();
    const second = requests.expectOne((request) => request.url === '/api/examquestions');
    expect(second.request.params.get('Page')).toBe('2');
    expect(second.request.params.get('examId')).toBe('exam');
    second.flush({ items: [{ id: 'q21', examId: 'exam', title: 'Next' }], allItemsCount: 25 });
    expect(questions.questions()).toHaveLength(21);
    expect(questions.questions()[20].id).toBe('q21');
  });

  it('derives the next page from the number of loaded items', () => {
    const full = Array.from({ length: 20 }, (_, index) => ({ id: `course-${index}` }));
    courses.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: full, allItemsCount: 45 });

    courses.loadMore().subscribe();
    const second = requests.expectOne((request) => request.url === '/api/courses');
    expect(second.request.params.get('Page')).toBe('2');
    second.flush({ items: full.map((item) => ({ id: `${item.id}-b` })), allItemsCount: 45 });

    courses.loadMore().subscribe();
    const third = requests.expectOne((request) => request.url === '/api/courses');
    expect(third.request.params.get('Page')).toBe('3');
    third.flush({ items: [{ id: 'last' }], allItemsCount: 45 });
    expect(courses.courses()).toHaveLength(41);
  });

  it('does not request more when everything is already loaded', () => {
    courses.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: [{ id: 'only' }], allItemsCount: 1 });
    courses.loadMore().subscribe();
    requests.expectNone((request) => request.url === '/api/courses');
  });

  it('reads the selected question submission directly without paginating submissions', () => {
    const submissions = TestBed.inject(SubmissionsService);
    const result = vi.fn();
    submissions.forQuestion('attempt', 'later-question').subscribe(result);
    requests
      .expectOne('/api/submissions/attempt/attempt/question/later-question')
      .flush({ id: 'submission', questionId: 'later-question', score: 0 });
    expect(result).toHaveBeenCalledWith(expect.objectContaining({ id: 'submission', score: 0 }));
    expect(submissions.current()?.id).toBe('submission');
    requests.expectNone((request) => request.url === '/api/submissions');
  });

  it('replaces the list when reset and loaded with new filters', () => {
    sections.loadMore({ courseId: 'first' }).subscribe();
    requests
      .expectOne((request) => request.url === '/api/sections')
      .flush({ items: [{ id: 'first-section' }], allItemsCount: 1 });
    sections.reset();
    sections.loadMore({ courseId: 'second' }).subscribe();
    const request = requests.expectOne((request) => request.url === '/api/sections');
    expect(request.request.params.get('courseId')).toBe('second');
    request.flush({ items: [{ id: 'second-section' }], allItemsCount: 1 });
    expect(sections.sections().map((item) => item.id)).toEqual(['second-section']);
  });

  it('reads a page for a form without touching the shared list', () => {
    courses.list(3).subscribe();
    const request = requests.expectOne((request) => request.url === '/api/courses');
    expect(request.request.params.get('Page')).toBe('3');
    request.flush({ items: [{ id: 'form-course' }], allItemsCount: 50 });
    expect(courses.courses()).toEqual([]);
    expect(courses.loading()).toBe(false);
  });

  it('reloads after a mutation in another resource instead of reusing the HTTP cache', () => {
    courses.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: [{ id: 'old-course' }], allItemsCount: 1 });
    sections
      .create({
        courseId: 'course',
        name: 'New section',
        instructorId: 'teacher',
        startTime: '10:00:00',
        days: [0],
      })
      .subscribe();
    requests.expectOne((request) => request.url === '/api/sections').flush({ id: 'new-section' });
    courses.reset();
    courses.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: [{ id: 'updated-course' }], allItemsCount: 1 });
    expect(courses.courses().map((item) => item.id)).toEqual(['updated-course']);
  });

  it('keeps the list when a mutation fails', () => {
    courses.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: [{ id: 'course', name: 'Original' }], allItemsCount: 1 });
    courses.update('course', { version: 'v1', name: 'Rejected' }).subscribe();
    requests
      .expectOne('/api/courses/course')
      .flush({ message: 'Conflict' }, { status: 409, statusText: 'Conflict' });
    expect(courses.courses()[0].name).toBe('Original');
  });

  it('reports a failed load and succeeds when it is retried', () => {
    courses.loadMore().subscribe({ error: () => {} });
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush(null, { status: 503, statusText: 'Unavailable' });
    expect(courses.error()).not.toBe('');
    expect(courses.loading()).toBe(false);

    courses.loadMore().subscribe();
    expect(courses.error()).toBe('');
    requests
      .expectOne((request) => request.url === '/api/courses')
      .flush({ items: [{ id: 'retried' }], allItemsCount: 1 });
    expect(courses.courses()[0].id).toBe('retried');
  });

  it('reports a failed update without emitting a successful result', () => {
    const success = vi.fn();
    courses.update('course', { version: 'v1', name: 'Duplicate' }).subscribe(success);
    expect(courses.saving()).toBe(true);
    requests
      .expectOne('/api/courses/course')
      .flush({ message: 'Name already exists.' }, { status: 409, statusText: 'Conflict' });
    expect(success).not.toHaveBeenCalled();
    expect(courses.saving()).toBe(false);
    expect(courses.actionError()).toBe('Name already exists.');
    expect(toast.error).toHaveBeenCalledOnce();
  });

  it('finishes adding questions after refreshing the exam and the question list', () => {
    const questions = TestBed.inject(ExamQuestionsService);
    const saved = vi.fn();
    const batch = {
      examId: 'exam',
      questions: [
        { title: 'New', description: 'Code', imagePath: null, maxScore: 10, displayOrder: 0 },
      ],
    };
    questions.createQuestions(batch).subscribe(saved);

    const create = requests.expectOne({ method: 'POST', url: '/api/examquestions' });
    expect(create.request.body).toEqual(batch);
    create.flush({ ids: ['question'] });
    requests.expectOne('/api/exams/exam').flush({ id: 'exam', version: 'v2' });
    requests
      .expectOne((request) => request.url === '/api/examquestions')
      .flush({ items: [{ id: 'question', examId: 'exam' }], allItemsCount: 1 });
    expect(saved).toHaveBeenCalledWith({ ids: ['question'] });
    expect(questions.saving()).toBe(false);
    expect(questions.questions()[0].id).toBe('question');
  });

  it('patches only the requested question fields and refreshes its exam', () => {
    const questions = TestBed.inject(ExamQuestionsService);
    const patch = { examId: 'exam', version: 'v1', maxScore: 5 };
    questions.update('question', patch).subscribe();

    const request = requests.expectOne({ method: 'PATCH', url: '/api/examquestions/question' });
    expect(request.request.body).toEqual(patch);
    request.flush(null);

    requests.expectOne('/api/exams/exam').flush({ id: 'exam', version: 'v2' });
    requests
      .expectOne((request) => request.url === '/api/examquestions')
      .flush({ items: [], allItemsCount: 0 });
  });

  it('stores server-computed openExamsCount per scope and resets it on reset', () => {
    const exams = TestBed.inject(ExamsService);
    exams.loadMore().subscribe();
    requests
      .expectOne((request) => request.url === '/api/exams')
      .flush({ items: [{ id: 'e1' }], allItemsCount: 25, openExamsCount: 7 });

    exams.loadMore({ sectionId: 'sec-1' }).subscribe();
    requests
      .expectOne((request) => request.url === '/api/exams' && request.params.get('sectionId') === 'sec-1')
      .flush({ items: [{ id: 'e2' }], allItemsCount: 10, openExamsCount: 3 });

    expect(exams.openCount()).toBe(7);
    expect(exams.openCountOf({ sectionId: 'sec-1' })()).toBe(3);

    exams.reset({ sectionId: 'sec-1' });
    expect(exams.openCount()).toBe(7);
    expect(exams.openCountOf({ sectionId: 'sec-1' })()).toBe(0);
  });
});
