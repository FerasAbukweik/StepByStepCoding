import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AmbientBlobsComponent } from '../../shared/components/ambient-blobs/ambient-blobs.component';
import { IconComponent } from '../../shared/components/icon/icon.component';

@Component({
  selector: 'app-account-help',
  imports: [RouterLink, AmbientBlobsComponent, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div
    class="relative flex min-h-dvh flex-col items-center justify-center overflow-hidden px-4 py-12 sm:px-6"
  >
    <app-ambient-blobs />

    <main class="w-full max-w-[440px]">
      <section class="glass-surface flex flex-col items-center rounded-card p-8 text-center">
        <div
          class="mb-5 flex h-12 w-12 items-center justify-center rounded-full bg-ios-blue-tint text-ios-blue-hover"
          aria-hidden="true"
        >
          <app-icon name="info" [size]="24" />
        </div>
        <h1 class="text-headline-lg font-semibold text-on-surface">Need an account?</h1>
        <p class="mt-3 text-body-md text-text-secondary">
          University accounts are managed by your department administrator. Contact your department
          to create an account, reset your password, or restore access.
        </p>
        <a routerLink="/login" class="button-primary mt-7 w-full">
          <app-icon name="arrow_back" [size]="18" />
          <span>Return to sign in</span>
        </a>
      </section>
    </main>
  </div>`,
})
export class AccountHelpComponent {}
