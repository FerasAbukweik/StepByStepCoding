import {
  computed,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CourseListComponent } from '../../shared/components/course-list/course-list.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { PageHeaderComponent } from '../../shared/components/page-header/page-header.component';
import { StatePanelComponent } from '../../shared/components/state-panel/state-panel.component';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';
import { CatalogFormComponent } from '../admin/components/catalog-form/catalog-form.component';
import { CoursesService } from '../../core/services/data/courses-service';
import { AuthService } from '../../core/services/data/auth-service';
import { SectionsService } from '../../core/services/data/sections-service';
import { ToastService } from '../../core/services/local/toast-service';
import { VisibleDirective } from '../../shared/directives/visible.directive';
import { CourseDTO } from '../../core/DTO/courses/course.dto';
import { SectionDTO } from '../../core/DTO/sections/section.dto';
import { UserRole } from '../../core/enums/user-role';

@Component({
  selector: 'app-courses',
  imports: [
    PageHeaderComponent,
    CourseListComponent,
    EmptyStateComponent,
    IconComponent,
    StatePanelComponent,
    ConfirmDialogComponent,
    CatalogFormComponent,
    VisibleDirective,
  ],
  templateUrl: './courses.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CoursesComponent {
  protected readonly UserRole = UserRole;
  protected readonly coursesData = inject(CoursesService);
  protected readonly sectionsData = inject(SectionsService);
  protected readonly service = computed(() =>
    this.tab() === 'courses' ? this.coursesData : this.sectionsData,
  );
  protected readonly saving = computed(
    () => this.coursesData.saving() || this.sectionsData.saving(),
  );
  protected readonly actionError = computed(
    () => this.coursesData.actionError() || this.sectionsData.actionError(),
  );
  private readonly toast = inject(ToastService);
  protected readonly auth = inject(AuthService);
  protected readonly tab = signal<'sections' | 'courses'>('sections');
  protected readonly formType = signal<'course' | 'section' | null>(null);
  protected readonly editing = signal<CourseDTO | SectionDTO | null>(null);
  protected readonly deleting = signal<{
    type: 'course' | 'section';
    item: CourseDTO | SectionDTO;
  } | null>(null);
  private readonly destroy = inject(DestroyRef);

  loadMore(): void {
    this.service().loadMore().pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  reload(): void {
    this.service().reset();
  }

  selectTab(tab: 'sections' | 'courses'): void {
    this.tab.set(tab);
    // The sentinel element is reused across tabs, so a tab that was never opened is loaded here.
    if (!this.service().loaded()) this.loadMore();
  }

  form(type: 'course' | 'section', item: CourseDTO | SectionDTO | null = null): void {
    this.coursesData.actionError.set('');
    this.sectionsData.actionError.set('');
    this.editing.set(item);
    this.formType.set(type);
  }

  saved(): void {
    this.formType.set(null);
    this.service().reset();
  }

  remove(): void {
    const target = this.deleting();
    if (!target || this.saving()) return;
    const api = target.type === 'course' ? this.coursesData : this.sectionsData;
    api
      .remove(target.item.id, target.item.version)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.toast.success('Deleted successfully.');
        this.deleting.set(null);
        this.saved();
      });
  }
}
