import { catchErrorToast } from '../../../core/Utilities/catch-error-toast';
import { apiError } from '../../../core/utils/api-error';
import { computed } from '@angular/core';
import { RosterComponent } from '../../admin/components/roster/roster.component';
import { ConfirmDialogComponent } from '../../../shared/components/confirm-dialog/confirm-dialog.component';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  input,
  signal,
} from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { EMPTY, finalize, switchMap, tap } from 'rxjs';
import { SectionsService } from '../../../core/services/data/sections-service';
import { LecturesService } from '../../../core/services/data/lectures-service';
import { ExamsService } from '../../../core/services/data/exams-service';
import { EnrollmentsService } from '../../../core/services/data/enrollments-service';
import { AuthService } from '../../../core/services/data/auth-service';
import { UserRole } from '../../../core/enums/user-role';
import { formatDays, formatTimeOnly } from '../../../core/enums/days.enum';
import { ToastService } from '../../../core/services/local/toast-service';
import { LectureDTO } from '../../../core/DTO/lectures/lecture.dto';
import { LectureTableComponent } from '../../../shared/components/lecture-table/lecture-table.component';
import { ExamTableComponent } from '../../../shared/components/exam-table/exam-table.component';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { LiveLectureBannerComponent } from '../../../shared/components/live-lecture-banner/live-lecture-banner.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { StatePanelComponent } from '../../../shared/components/state-panel/state-panel.component';
import { VisibleDirective } from '../../../shared/directives/visible.directive';
import { LectureFormComponent } from '../../admin/components/lecture-form/lecture-form.component';

@Component({
  selector: 'app-section',
  imports: [
    RouterLink,
    PageHeaderComponent,
    LiveLectureBannerComponent,
    IconComponent,
    LectureTableComponent,
    ExamTableComponent,
    StatePanelComponent,
    VisibleDirective,
    LectureFormComponent,
    RosterComponent,
    ConfirmDialogComponent,
  ],
  templateUrl: './section.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SectionComponent {
  readonly sectionId = input.required<string>();
  protected readonly sectionsData = inject(SectionsService);
  protected readonly lecturesData = inject(LecturesService);
  protected readonly examsData = inject(ExamsService);
  protected readonly enrollmentsData = inject(EnrollmentsService);
  protected readonly section = this.sectionsData.current;
  protected readonly sectionDescription = computed(() => {
    const s = this.section();
    if (!s) return '';
    return [s.instructorName, formatDays(s.days), formatTimeOnly(s.startTime)]
      .filter(Boolean)
      .join(' · ');
  });
  /** These lists live in the services, so coming back to this section shows them without fetching. */
  protected readonly lectureScope = computed(() =>
    this.lecturesData.scope({ sectionId: this.sectionId() }),
  );
  protected readonly examScope = computed(() => this.examsData.scope({ sectionId: this.sectionId() }));
  protected readonly examOpenCount = computed(() =>
    this.examsData.openCountOf({ sectionId: this.sectionId() })(),
  );
  protected readonly lectures = computed(() => this.lectureScope().items());
  protected readonly exams = computed(() => this.examScope().items());
  protected readonly saving = this.lecturesData.saving;
  protected readonly loadingMore = computed(() => this.lectureScope().loading());
  protected readonly hasMore = computed(() => this.lectureScope().hasMore());
  protected readonly live = computed(() => this.lectures().find((lecture) => lecture.status === 2));
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly actionError = this.lecturesData.actionError;
  protected readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly destroy = inject(DestroyRef);
  protected readonly tab = signal<'lectures' | 'exams' | 'students'>('lectures');
  protected readonly canManage = computed(
    () =>
      this.auth.hasRole(UserRole.Admin) ||
      (this.auth.hasRole(UserRole.Instructor) &&
        this.section()?.instructorId === this.auth.user()?.id),
  );
  protected readonly editingLecture = signal<LectureDTO | null>(null);
  protected readonly pendingLecture = signal<LectureDTO | null>(null);
  protected readonly deletingLecture = signal<LectureDTO | null>(null);
  protected readonly showCreate = signal(false);

  constructor() {
    toObservable(this.sectionId)
      .pipe(
        switchMap((id) => this.loadSection(id)),
        takeUntilDestroyed(),
      )
      .subscribe();
  }

  load(): void {
    this.lecturesData.reset({ sectionId: this.sectionId() });
    this.examsData.reset({ sectionId: this.sectionId() });
    this.loadSection(this.sectionId(), true).pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  moreExams(): void {
    this.examsData
      .loadMore({ sectionId: this.sectionId() })
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe();
  }

  more(): void {
    this.lecturesData
      .loadMore({ sectionId: this.sectionId() })
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe();
  }

  refresh(): void {
    this.showCreate.set(false);
    this.editingLecture.set(null);
  }

  edit(lecture: LectureDTO): void {
    this.editingLecture.set(lecture);
    this.showCreate.set(true);
  }

  changeStatus(lecture: LectureDTO): void {
    this.pendingLecture.set(lecture);
  }

  confirmStatus(): void {
    const lecture = this.pendingLecture();
    if (!lecture || this.saving()) return;
    const action =
      lecture.status === 1
        ? this.lecturesData.start(lecture.id, lecture.version)
        : this.lecturesData.end(lecture.id, lecture.version);
    action.pipe(takeUntilDestroyed(this.destroy)).subscribe(() => {
      this.pendingLecture.set(null);
      this.toast.success(lecture.status === 1 ? 'Lecture started.' : 'Lecture ended.');
      this.refresh();
    });
  }

  removeLecture(): void {
    const lecture = this.deletingLecture();
    if (!lecture || this.saving()) return;
    this.lecturesData
      .remove(lecture.id, lecture.version)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.deletingLecture.set(null);
        this.toast.success('Lecture deleted.');
        this.refresh();
      });
  }
  /** Reads the section itself once; its lectures and exams load when their `visible` sentinel shows. */
  private loadSection(id: string, force = false) {
    this.error.set('');
    if (force || this.enrollmentsData.sectionId() !== id) {
      this.enrollmentsData.reset();
    }
    if (!force && this.sectionsData.current()?.id === id) {
      this.loading.set(false);
      return EMPTY;
    }
    this.loading.set(true);
    return this.sectionsData.get(id).pipe(
      tap((section) => this.sectionsData.current.set(section)),
      tap({ error: (error) => this.error.set(apiError(error)) }),
      catchErrorToast('Could not load this course section.', this.toast),
      finalize(() => this.loading.set(false)),
    );
  }
}
