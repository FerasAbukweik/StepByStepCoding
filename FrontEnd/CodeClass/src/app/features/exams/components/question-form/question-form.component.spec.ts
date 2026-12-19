import { ComponentFixture, TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { of } from 'rxjs';
import { ExamQuestionsService } from '../../../../core/services/data/exam-questions-service';
import { ExamsService } from '../../../../core/services/data/exams-service';
import { ToastService } from '../../../../core/services/local/toast-service';
import { QuestionFormComponent } from './question-form.component';

describe('QuestionFormComponent', () => {
  let fixture: ComponentFixture<QuestionFormComponent>;
  let root: HTMLElement;
  const createQuestions = vi.fn(() => of({ ids: ['first', 'second'] }));
  const update = vi.fn(() => of(undefined));

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      imports: [QuestionFormComponent],
      providers: [
        {
          provide: ExamQuestionsService,
          useValue: {
            createQuestions,
            update,
            saving: () => false,
            actionError: () => '',
            loadedItems: () => [],
            total: () => 0,
          },
        },
        { provide: ExamsService, useValue: { current: () => ({ id: 'exam' }) } },
        { provide: ToastService, useValue: { success: vi.fn() } },
      ],
    });
    fixture = TestBed.createComponent(QuestionFormComponent);
    root = fixture.nativeElement;
    const dialog = root.querySelector('dialog')!;
    dialog.showModal = vi.fn();
  });

  afterEach(() => fixture.destroy());

  function fill(row: number, name: string, value: string) {
    const field = root.querySelectorAll<HTMLInputElement>(`[formControlName="${name}"]`)[row];
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  it('validates every row and sends the questions together', () => {
    fixture.detectChanges();
    root.querySelector<HTMLButtonElement>('form > button')!.click();
    fixture.detectChanges();

    fill(0, 'title', ' First ');
    fill(0, 'description', 'Problem A');
    fixture.componentInstance.save();
    expect(createQuestions).not.toHaveBeenCalled();

    fill(1, 'title', 'Second');
    fill(1, 'description', 'Problem B');
    fill(1, 'displayOrder', '0');
    fixture.componentInstance.save();
    expect(createQuestions).not.toHaveBeenCalled();

    fill(1, 'displayOrder', '1');
    fixture.componentInstance.save();
    expect(createQuestions).toHaveBeenCalledTimes(1);
    expect(createQuestions).toHaveBeenCalledWith({
      examId: 'exam',
      questions: [
        {
          title: 'First',
          description: 'Problem A',
          imagePath: null,
          maxScore: 10,
          displayOrder: 0,
        },
        {
          title: 'Second',
          description: 'Problem B',
          imagePath: null,
          maxScore: 10,
          displayOrder: 1,
        },
      ],
    });
  });

  it('edits the existing question without creating a batch', () => {
    fixture.componentRef.setInput('question', {
      id: 'first',
      examId: 'exam',
      version: 'v1',
      title: 'First',
      description: 'Problem A',
      imagePath: null,
      maxScore: 10,
      displayOrder: 0,
    });
    fixture.detectChanges();
    fill(0, 'title', 'Edited');
    fixture.componentInstance.save();
    expect(update).toHaveBeenCalledWith('first', {
      examId: 'exam',
      title: 'Edited',
      version: 'v1',
    });
    expect(createQuestions).not.toHaveBeenCalled();
  });
});
