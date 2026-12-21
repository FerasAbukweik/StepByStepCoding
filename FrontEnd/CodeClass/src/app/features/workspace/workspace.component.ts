import { ChangeDetectionStrategy, Component, inject, viewChild } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/data/auth-service';
import { CodePageComponent } from '../../shared/components/code-page/code-page.component';
import { IconComponent } from '../../shared/components/icon/icon.component';

@Component({
  selector: 'app-workspace',
  imports: [RouterLink, CodePageComponent, IconComponent],
  template: `<div class="flex min-h-full flex-col">
    @if (auth.user()?.fileId; as id) {
      <app-code-page [fileId]="id">
        <nav aria-label="Breadcrumb" class="mb-1 flex items-center gap-1 text-xs font-medium text-text-muted">
          <a routerLink="/" class="transition-colors hover:text-ios-blue-hover">CodeClass</a>
          <app-icon name="chevron_right" [size]="14" />
          <span class="text-text-secondary">My workspace</span>
        </nav>
        <h1 class="text-headline-md font-semibold tracking-tight text-on-surface sm:text-headline-lg">
          My workspace
        </h1>
        <p class="mt-1 text-body-sm text-text-secondary">
          Your personal code file. Changes are saved to your account and synchronized across your
          open sessions.
        </p>
      </app-code-page>
    }
  </div>`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WorkspaceComponent {
  private readonly editor = viewChild(CodePageComponent);

  protected readonly auth = inject(AuthService);

  hasUnsavedChanges(): boolean {
    return this.editor()?.hasUnsavedChanges() ?? false;
  }
}
