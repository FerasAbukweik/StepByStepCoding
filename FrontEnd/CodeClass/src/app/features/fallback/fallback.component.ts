import { Location } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../../shared/components/icon/icon.component';

@Component({
  selector: 'app-fallback',
  imports: [RouterLink, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div class="page-container flex min-h-[75vh] items-center justify-center">
    <section class="glass-surface flex w-full max-w-lg flex-col items-center rounded-card p-8 text-center sm:p-10">
      <div
        class="mb-4 flex h-14 w-14 items-center justify-center rounded-full"
        [class]="content().iconBg"
        aria-hidden="true"
      >
        <app-icon [name]="content().icon" [size]="26" />
      </div>
      <p class="text-sm font-semibold tracking-wide text-text-muted">{{ code() }}</p>
      <h1 class="mt-2 text-headline-lg font-semibold text-on-surface">{{ content().title }}</h1>
      <p class="mt-3 max-w-md text-body-md text-text-secondary">{{ content().message }}</p>
      <div class="mt-8 flex flex-wrap justify-center gap-3">
        <a routerLink="/" class="button-primary">Go home</a>
        <button type="button" class="button-secondary" (click)="back()">Go back</button>
      </div>
    </section>
  </div>`,
})
export class FallbackComponent {
  readonly code = input('404');
  private readonly location = inject(Location);

  protected readonly content = computed(() => {
    switch (this.code()) {
      case '403':
        return {
          icon: 'lock',
          iconBg: 'bg-warning-tint text-warning',
          title: 'Access denied',
          message: 'Your account does not have permission to open this page.',
        };
      case '503':
        return {
          icon: 'cloud_off',
          iconBg: 'bg-error-tint text-error',
          title: 'Service unavailable',
          message:
            'Please try again shortly. You can return to the previous page and retry your request.',
        };
      default:
        return {
          icon: 'explore_off',
          iconBg: 'bg-ios-blue-tint text-ios-blue-hover',
          title: 'Page not found',
          message: 'This page may have moved or the link may be incorrect.',
        };
    }
  });

  back(): void {
    this.location.back();
  }
}
