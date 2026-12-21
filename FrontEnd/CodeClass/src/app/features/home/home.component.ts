import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UserRole } from '../../core/enums/user-role';
import { AuthService } from '../../core/services/data/auth-service';
import { ExamsService } from '../../core/services/data/exams-service';
import { LecturesService } from '../../core/services/data/lectures-service';
import { SectionsService } from '../../core/services/data/sections-service';
import { CourseListComponent } from '../../shared/components/course-list/course-list.component';
import { ExamTableComponent } from '../../shared/components/exam-table/exam-table.component';
import { FeedStatusComponent } from '../../shared/components/feed-status/feed-status.component';
import { LectureTableComponent } from '../../shared/components/lecture-table/lecture-table.component';
import { LiveLectureBannerComponent } from '../../shared/components/live-lecture-banner/live-lecture-banner.component';
import { PageHeaderComponent } from '../../shared/components/page-header/page-header.component';
import {
  QuickAction,
  QuickActionCardComponent,
} from '../../shared/components/quick-action-card/quick-action-card.component';

@Component({
  selector: 'app-home',
  imports: [
    PageHeaderComponent,
    QuickActionCardComponent,
    LiveLectureBannerComponent,
    ExamTableComponent,
    LectureTableComponent,
    CourseListComponent,
    FeedStatusComponent,
  ],
  templateUrl: './home.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HomeComponent {
  protected readonly auth = inject(AuthService);
  protected readonly examsData = inject(ExamsService);
  protected readonly lecturesData = inject(LecturesService);
  protected readonly sectionsData = inject(SectionsService);
  private readonly destroy = inject(DestroyRef);

  protected readonly greeting = computed(() => {
    const name = this.auth.user()?.fullName?.trim() || 'there';
    if (this.auth.canTeach()) return `Welcome, ${name}`;
    const first = name.split(/\s+/)[0];
    const hour = new Date().getHours();
    const part = hour < 12 ? 'Good morning' : hour < 18 ? 'Good afternoon' : 'Good evening';
    return `${part}, ${first}`;
  });

  protected readonly subtitle = computed(() =>
    this.auth.canTeach()
      ? 'Manage your teaching and academic work from one place.'
      : "Here's what's happening today.",
  );

  protected readonly sectionsHeading = computed(() =>
    this.auth.hasRole(UserRole.Admin) ? 'Course sections' : 'My sections',
  );

  protected readonly quickActions = computed<QuickAction[]>(() => {
    if (!this.auth.canTeach()) return [];
    return [
      {
        link: '/courses',
        icon: 'menu_book',
        tone: 'blue',
        title: this.auth.hasRole(UserRole.Admin) ? 'Courses & sections' : 'My sections',
        description: 'Manage courses and lectures',
      },
      {
        link: '/exams',
        icon: 'assignment',
        tone: 'success',
        title: 'Exams & grading',
        description: 'Publish exams and review marks',
      },
      {
        link: '/users',
        icon: 'person_add',
        tone: 'warning',
        title: 'Create account',
        description: 'Add students or instructors',
      },
    ];
  });

  loadMoreExams(): void {
    this.examsData.loadMore().pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  loadMoreLectures(): void {
    this.lecturesData.loadMore().pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  loadMoreSections(): void {
    this.sectionsData.loadMore().pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }
}
