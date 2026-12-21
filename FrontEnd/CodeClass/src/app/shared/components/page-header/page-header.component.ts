import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../icon/icon.component';

export interface BreadcrumbItem {
  label: string;
  link?: string | unknown[];
}

@Component({
  selector: 'app-page-header',
  imports: [RouterLink, IconComponent],
  styleUrl: './page-header.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<header class="page-heading" [class.compact]="compact()">
    <div class="min-w-0">
      @if (crumbs().length) {
        <nav aria-label="Breadcrumb" class="mb-2 flex flex-wrap items-center gap-1 text-xs font-medium text-text-muted">
          @for (crumb of crumbs(); track crumb.label; let last = $last) {
            @if (crumb.link && !last) {
              <a [routerLink]="crumb.link" class="transition-colors hover:text-ios-blue-hover">
                {{ crumb.label }}
              </a>
            } @else {
              <span [class.text-text-secondary]="last">{{ crumb.label }}</span>
            }
            @if (!last) {
              <app-icon name="chevron_right" [size]="14" />
            }
          }
        </nav>
      }
      <h1>{{ title() }}</h1>
      @if (description()) {
        <p class="page-description">{{ description() }}</p>
      }
    </div>
    <div class="flex flex-wrap items-center gap-2">
      <ng-content />
    </div>
  </header>`,
})
export class PageHeaderComponent {
  readonly crumbs = input<BreadcrumbItem[]>([]);
  readonly title = input.required<string>();
  readonly description = input('');
  readonly compact = input(false);
}
