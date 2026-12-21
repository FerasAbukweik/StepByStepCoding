import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { SectionDTO } from '../../../core/DTO/sections/section.dto';
import { LecturesService } from '../../../core/services/data/lectures-service';
import { EmptyStateComponent } from '../empty-state/empty-state.component';
import { SectionCardComponent } from '../section-card/section-card.component';

@Component({
  selector: 'app-course-list',
  imports: [SectionCardComponent, EmptyStateComponent],
  templateUrl: './course-list.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CourseListComponent {
  readonly layout = input<'grid' | 'row'>('grid');
  readonly manage = input(false);
  readonly showHeading = input(true);
  readonly heading = input('My sections');
  readonly total = input<number | null>(null);
  readonly loaded = input(true);
  readonly edit = output<SectionDTO>();
  readonly remove = output<SectionDTO>();
  readonly sections = input.required<SectionDTO[]>();
  protected readonly lecturesData = inject(LecturesService);

  protected readonly count = computed(() => this.total() ?? this.sections().length);

  hasLive(id: string): boolean {
    return this.lecturesData.live().some((lecture) => lecture.sectionId === id);
  }
}
