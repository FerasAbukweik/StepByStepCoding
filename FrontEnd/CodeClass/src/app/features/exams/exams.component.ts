import { LazySelectComponent, SelectOption } from '../../shared/components/lazy-select/lazy-select.component';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { ExamsService } from '../../core/services/data/exams-service';
import { AuthService } from '../../core/services/data/auth-service';
import { SectionsService } from '../../core/services/data/sections-service';
import { ExamDTO } from '../../core/DTO/exams/exam.dto';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ExamRowComponent } from '../../shared/components/exam-row/exam-row.component';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { PageHeaderComponent } from '../../shared/components/page-header/page-header.component';
import { StatePanelComponent } from '../../shared/components/state-panel/state-panel.component';
import { VisibleDirective } from '../../shared/directives/visible.directive';
import { ExamFormComponent } from '../admin/components/exam-form/exam-form.component';

@Component({
  selector: 'app-exams',
  imports: [
    PageHeaderComponent,
    ExamRowComponent,
    EmptyStateComponent,
    IconComponent,
    StatePanelComponent,
    VisibleDirective,
    ExamFormComponent,
    LazySelectComponent,
  ],
  templateUrl: './exams.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExamsComponent implements OnInit {
  protected readonly service = inject(ExamsService);
  protected readonly auth = inject(AuthService);
  protected readonly sectionsData = inject(SectionsService);
  protected readonly creating = signal(false);
  readonly section = input('');
  protected readonly sectionId = signal('');
  /** The exams of the chosen section (or all), kept in the service when this page closes. */
  protected readonly scope = computed(() =>
    this.service.scope({ sectionId: this.sectionId() || undefined }),
  );
  private readonly destroy = inject(DestroyRef);
  private readonly router = inject(Router);

  ngOnInit(): void {
    this.sectionId.set(this.section());
  }

  protected readonly sectionOptions = computed<SelectOption[]>(() =>
    this.sectionsData.sections().map((section) => ({
      id: section.id,
      label: `${section.courseName} · ${section.name}`,
    })),
  );

  moreSections(): void {
    this.sectionsData.loadMore().pipe(takeUntilDestroyed(this.destroy)).subscribe();
  }

  chooseSection(id: string): void {
    this.sectionId.set(id);
    // The sentinel element is reused between lists, so a list never opened is loaded here.
    if (!this.scope().loaded()) this.loadMore();
  }

  reload(): void {
    this.service.reset(this.scope().filters);
    this.loadMore();
  }

  loadMore(): void {
    this.service
      .loadMore(this.scope().filters)
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe();
  }

  created(id: string): void {
    this.creating.set(false);
    void this.router.navigate(['/exams', id]);
  }

  status(exam: ExamDTO): string {
    if (exam.status === 1) return 'Draft';
    if (exam.status === 3 || Date.now() >= new Date(exam.deadline).getTime()) return 'Closed';
    return Date.now() < new Date(exam.startsAt).getTime() ? 'Upcoming' : 'Open';
  }
}
