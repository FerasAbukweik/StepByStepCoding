import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../shared/components/sidebar/sidebar.component';
import { TopbarComponent } from '../shared/components/topbar/topbar.component';
import { SignalRService } from '../core/services/signalr/signalr-service';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  template: `<div class="h-dvh flex overflow-hidden bg-app text-textPrimary">
    @if (menuOpen()) {
      <button
        class="fixed inset-0 z-40 bg-black/50 md:hidden"
        aria-label="Close navigation"
        (click)="menuOpen.set(false)"
      ></button>
    }
    <div class="sidebar-container" [class.mobile-open]="menuOpen()">
      <app-sidebar (chosen)="menuOpen.set(false)" />
    </div>
    <div class="flex min-w-0 flex-1 flex-col">
      <app-topbar (menu)="menuOpen.update(toggle)" />
      <main id="main-content" class="flex-1 min-h-0 overflow-y-auto custom-scrollbar">
        <router-outlet />
      </main>
    </div>
  </div>`,
})
export class MainLayoutComponent implements OnInit {
  private readonly hub = inject(SignalRService);
  private readonly destroy = inject(DestroyRef);
  protected readonly menuOpen = signal(false);
  protected readonly toggle = (value: boolean) => !value;

  ngOnInit(): void {
    void this.hub.start().catch(() => undefined);
    this.destroy.onDestroy(() => void this.hub.stop());
  }
}
