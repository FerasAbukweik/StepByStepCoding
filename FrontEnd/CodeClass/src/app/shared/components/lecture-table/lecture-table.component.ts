import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LectureDTO } from '../../../core/DTO/lectures/lecture.dto';
import { SectionsService } from '../../../core/services/data/sections-service';
import { AuthService } from '../../../core/services/data/auth-service';
import { LectureStatusComponent } from '../lecture-status/lecture-status.component';

@Component({
  selector: 'app-lecture-table',
  imports: [DatePipe, RouterLink, LectureStatusComponent],
  templateUrl: './lecture-table.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LectureTableComponent {
  readonly manage = input(false);
  readonly edit = output<LectureDTO>();
  readonly changeStatus = output<LectureDTO>();
  readonly remove = output<LectureDTO>();
  readonly lectures = input.required<LectureDTO[]>();
  readonly title = input('Lectures');
  protected readonly sectionsData = inject(SectionsService);
  protected readonly auth = inject(AuthService);
}
