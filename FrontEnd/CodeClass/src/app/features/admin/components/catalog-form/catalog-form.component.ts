import { LazySelectComponent, SelectOption } from '../../../../shared/components/lazy-select/lazy-select.component';
import { changedFields } from '../../../../core/Utilities/changed-fields';
import { DAYS_OPTIONS, DaysEnum } from '../../../../core/enums/days.enum';
import {
  computed,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, finalize } from 'rxjs';
import { DialogComponent } from '../../../../shared/components/dialog/dialog.component';
import { UserSelectComponent } from '../user-select/user-select.component';
import { UserRole } from '../../../../core/enums/user-role';
import { CourseDTO } from '../../../../core/DTO/courses/course.dto';
import { SectionDTO } from '../../../../core/DTO/sections/section.dto';
import { CoursesService } from '../../../../core/services/data/courses-service';
import { SectionsService } from '../../../../core/services/data/sections-service';
import { catchErrorToast } from '../../../../core/Utilities/catch-error-toast';
import { ToastService } from '../../../../core/services/local/toast-service';

@Component({
  selector: 'app-catalog-form',
  imports: [ReactiveFormsModule, DialogComponent, UserSelectComponent, LazySelectComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<app-dialog
    [heading]="(item() ? 'Edit ' : 'New ') + type()"
    [busy]="saving()"
    (closed)="closed.emit()"
  >
    <form [formGroup]="form" (ngSubmit)="save()" class="space-y-5">
      @if (type() === 'section' && !item()) {
        <div class="form-label relative z-30">
          Course
          <app-lazy-select
            placeholder="Select a course"
            ariaLabel="Course"
            [options]="courseOptions()"
            [value]="form.controls.courseId.value"
            [hasMore]="moreCourses()"
            [loading]="coursesLoading()"
            [invalid]="form.controls.courseId.invalid && form.controls.courseId.touched"
            (chosen)="chooseCourse($event)"
            (more)="loadCourses()"
          />
        </div>
      }
      <label class="form-label"
        >{{ type() === 'course' ? 'Course name' : 'Section name'
        }}<input class="form-input mt-2" formControlName="name" maxlength="150"
      /></label>
      @if (type() === 'section') {
        <label class="form-label">
          Start time
          <input type="time" class="form-input mt-2" formControlName="startTime" />
        </label>
        <fieldset class="space-y-2">
          <legend class="form-label">Days</legend>
          <div class="flex flex-wrap gap-2">
            @for (day of dayOptions; track day.value) {
              <button
                type="button"
                class="rounded-pill px-3.5 py-1.5 text-sm font-medium transition-colors"
                [class]="
                  isDaySelected(day.value)
                    ? 'bg-ios-blue text-white'
                    : 'glass-interactive text-text-secondary hover:text-on-surface'
                "
                [attr.aria-pressed]="isDaySelected(day.value)"
                (click)="toggleDay(day.value)"
              >
                {{ day.short }}
              </button>
            }
          </div>
        </fieldset>
        <app-user-select
          [role]="UserRole.Instructor"
          [selectedId]="form.controls.instructorId.value"
          [selectedName]="instructorName()"
          (selected)="form.controls.instructorId.setValue($event)"
        />
      }
      @if (form.invalid && form.touched) {
        <p class="rounded-control bg-error-tint px-4 py-3 text-body-sm text-error" role="alert">
          Complete the required fields.
        </p>
      }
      @if (error()) {
        <p class="rounded-control bg-error-tint px-4 py-3 text-body-sm text-error" role="alert">
          {{ error() }}
        </p>
      }
      <footer class="flex justify-end gap-3 border-t glass-divider pt-4">
        <button
          type="button"
          class="button-secondary"
          [disabled]="saving()"
          (click)="closed.emit()"
        >
          Cancel</button
        ><button class="button-primary" [disabled]="saving()">
          {{ saving() ? 'Saving…' : 'Save ' + type() }}
        </button>
      </footer>
    </form>
  </app-dialog>`,
})
export class CatalogFormComponent implements OnInit {
  protected readonly UserRole = UserRole;
  protected readonly dayOptions = DAYS_OPTIONS;
  readonly type = input.required<'course' | 'section'>();
  readonly item = input<CourseDTO | SectionDTO | null>(null);
  readonly closed = output<void>();
  readonly saved = output<void>();
  private readonly coursesData = inject(CoursesService);
  private readonly sectionsData = inject(SectionsService);
  protected readonly saving = computed(
    () => this.coursesData.saving() || this.sectionsData.saving(),
  );
  protected readonly error = computed(
    () => this.coursesData.actionError() || this.sectionsData.actionError(),
  );
  protected readonly courses = signal<CourseDTO[]>([]);
  protected readonly coursesLoading = signal(false);
  protected readonly moreCourses = signal(true);
  private coursePage = 0;
  private courseCount = 0;
  private readonly destroy = inject(DestroyRef);
  private readonly toast = inject(ToastService);
  private readonly formBuilder = inject(FormBuilder).nonNullable;

  protected readonly form = this.formBuilder.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    courseId: '',
    instructorId: '',
    startTime: '',
    days: this.formBuilder.control<DaysEnum[]>([]),
  });

  ngOnInit(): void {
    const item = this.item();
    if (item) {
      this.form.patchValue(item);
      if (this.type() === 'section') {
        const section = item as SectionDTO;
        this.form.controls.startTime.setValue(section.startTime ? section.startTime.slice(0, 5) : '');
        this.form.controls.days.setValue([...(section.days ?? [])]);
      }
    }
    if (this.type() === 'section') {
      this.form.controls.instructorId.addValidators(Validators.required);
      this.form.controls.instructorId.updateValueAndValidity();
      this.form.controls.startTime.addValidators(Validators.required);
      this.form.controls.startTime.updateValueAndValidity();
      this.form.controls.days.addValidators(Validators.required);
      this.form.controls.days.updateValueAndValidity();
      if (!item) {
        this.form.controls.courseId.addValidators(Validators.required);
        this.form.controls.courseId.updateValueAndValidity();
      }
    }
  }

  protected isDaySelected(day: DaysEnum): boolean {
    return this.form.controls.days.value.includes(day);
  }

  protected toggleDay(day: DaysEnum): void {
    const current = this.form.controls.days.value;
    const next = current.includes(day)
      ? current.filter((d) => d !== day)
      : [...current, day].sort((a, b) => a - b);
    this.form.controls.days.setValue(next);
    this.form.controls.days.markAsDirty();
    this.form.controls.days.markAsTouched();
  }

  protected readonly courseOptions = computed<SelectOption[]>(() =>
    this.courses().map((course) => ({ id: course.id, label: course.name })),
  );

  chooseCourse(id: string): void {
    this.form.controls.courseId.setValue(id);
    this.form.controls.courseId.markAsTouched();
  }

  loadCourses(): void {
    if (this.coursesLoading()) return;
    this.coursesLoading.set(true);
    const page = this.coursePage + 1;
    this.coursesData
      .list(page)
      .pipe(
        catchErrorToast('Could not load courses.', this.toast),
        finalize(() => this.coursesLoading.set(false)),
        takeUntilDestroyed(this.destroy),
      )
      .subscribe((result) => {
        this.coursePage = page;
        this.courseCount += result.items.length;
        this.moreCourses.set(this.courseCount < result.allItemsCount);
        this.courses.update((items) => [...items, ...result.items]);
      });
  }

  instructorName(): string {
    return (this.item() as SectionDTO | null)?.instructorName ?? '';
  }

  save(): void {
    this.form.updateValueAndValidity();
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) return;
    const value = this.form.getRawValue();
    if (!value.name.trim()) return;
    const item = this.item();
    let action: Observable<unknown>;
    if (this.type() === 'course') {
      action = item
        ? this.coursesData.update(item.id, {
            version: item.version,
            ...changedFields(item, { name: value.name.trim() }),
          })
        : this.coursesData.create({ name: value.name.trim() });
    } else {
      const existing = item as SectionDTO | null;
      const startTime = value.startTime.length === 5 ? `${value.startTime}:00` : value.startTime;
      const days = [...value.days].sort((a, b) => a - b);
      const section = {
        name: value.name.trim(),
        instructorId: value.instructorId,
        startTime,
        days,
      };
      const existingDays = [...(existing?.days ?? [])].sort((a, b) => a - b);
      const daysChanged =
        existing !== null &&
        (existingDays.length !== days.length ||
          existingDays.some((day, index) => day !== days[index]));
      action = existing
        ? this.sectionsData.update(existing.id, {
            version: existing.version,
            ...changedFields(
              {
                name: existing.name,
                instructorId: existing.instructorId,
                startTime: existing.startTime,
              },
              {
                name: section.name,
                instructorId: section.instructorId,
                startTime: section.startTime,
              },
            ),
            ...(daysChanged ? { days } : {}),
          })
        : this.sectionsData.create({ ...section, courseId: value.courseId });
    }
    action.pipe(takeUntilDestroyed(this.destroy)).subscribe(() => {
      this.toast.success('Saved successfully.');
      this.saved.emit();
    });
  }
}
