import { changedFields } from '../../../../core/Utilities/changed-fields';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  inject,
  input,
  output,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { DialogComponent } from '../../../../shared/components/dialog/dialog.component';
import { ExamQuestionsService } from '../../../../core/services/data/exam-questions-service';
import { ExamsService } from '../../../../core/services/data/exams-service';
import { ToastService } from '../../../../core/services/local/toast-service';
import { ExamQuestionDTO } from '../../../../core/DTO/examquestions/exam-question.dto';

@Component({
  selector: 'app-question-form',
  imports: [ReactiveFormsModule, DialogComponent],
  templateUrl: './question-form.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QuestionFormComponent implements OnInit {
  readonly question = input<ExamQuestionDTO | null>(null);
  readonly closed = output<void>();
  readonly saved = output<void>();
  protected readonly questionsData = inject(ExamQuestionsService);
  private readonly examsData = inject(ExamsService);
  private readonly toast = inject(ToastService);
  private readonly destroy = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder).nonNullable;

  protected readonly questions = this.formBuilder.array<ReturnType<typeof this.questionGroup>>([], {
    validators: (control) => {
      const orders = control.value.map((item: { displayOrder: number }) => item.displayOrder);
      return new Set(orders).size === orders.length ? null : { duplicateOrder: true };
    },
  });
  protected readonly form = this.formBuilder.group({ questions: this.questions });

  ngOnInit(): void {
    const existing = this.question();
    if (existing) {
      this.questions.push(this.questionGroup(existing.displayOrder));
      this.questions.at(0).patchValue({ ...existing, imagePath: existing.imagePath ?? '' });
    } else {
      this.appendRow();
    }
  }

  protected appendRow(): void {
    const next =
      Math.max(
        (this.examsData.current()?.questionsCount ?? this.questionsData.total()) - 1,
        ...this.questionsData.questions().map((item) => item.displayOrder),
        ...this.questions.controls.map((row) => row.controls.displayOrder.value),
      ) + 1;

    this.questions.push(this.questionGroup(next));
  }

  save(): void {
    this.form.markAllAsTouched();
    if (!this.questions.length || this.form.invalid || this.questionsData.saving()) return;

    const questions = this.questions.getRawValue().map((value) => ({
      ...value,
      title: value.title.trim(),
      description: value.description.trim(),
      imagePath: value.imagePath.trim() || null,
    }));

    const existing = this.question();
    const action: Observable<unknown> = existing
      ? this.questionsData.update(existing.id, {
          examId: existing.examId,
          version: existing.version,
          ...changedFields(existing, questions[0]),
        })
      : this.questionsData.createQuestions({ examId: this.examsData.current()!.id, questions });

    action.pipe(takeUntilDestroyed(this.destroy)).subscribe(() => {
      this.toast.success(existing ? 'Question updated.' : 'Questions saved.');
      this.saved.emit();
    });
  }

  private questionGroup(displayOrder: number) {
    return this.formBuilder.group({
      title: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(250)]],
      description: [
        '',
        [Validators.required, Validators.pattern(/\S/), Validators.maxLength(20000)],
      ],
      imagePath: ['', Validators.maxLength(1024)],
      maxScore: [
        10,
        [
          Validators.required,
          Validators.min(0.01),
          Validators.max(10000),
          Validators.pattern(/^\d+(\.\d{1,2})?$/),
        ],
      ],
      displayOrder: [
        displayOrder,
        [Validators.required, Validators.min(0), Validators.max(1000), Validators.pattern(/^\d+$/)],
      ],
    });
  }
}
