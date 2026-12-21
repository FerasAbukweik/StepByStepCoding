import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AmbientBlobsComponent } from '../shared/components/ambient-blobs/ambient-blobs.component';
import { SidebarComponent } from '../shared/components/sidebar/sidebar.component';
import { TopbarComponent } from '../shared/components/topbar/topbar.component';
import { SignalRService } from '../core/services/signalr/signalr-service';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, AmbientBlobsComponent, SidebarComponent, TopbarComponent],
  styleUrl: './main-layout.component.css',
  template: `<div class="relative min-h-dvh overflow-x-hidden">
    <app-ambient-blobs />

    <!-- Mobile slide-over backdrop -->
    @if (menuOpen()) {
      <button
        type="button"
        class="fixed inset-0 z-40 lg:hidden"
        style="background: var(--glass-backdrop); backdrop-filter: blur(6px);"
        aria-label="Close navigation"
        (click)="menuOpen.set(false)"
      ></button>
    }

    <!-- Desktop floating glass sidebar + Mobile glass drawer -->
    <div
      class="fixed z-50 transition-transform duration-200 lg:translate-x-0 floating-sidebar"
      [class.translate-x-0]="menuOpen()"
      [class.-translate-x-[calc(100%+2rem)]]="!menuOpen()"
    >
      <app-sidebar (chosen)="menuOpen.set(false)" />
    </div>

    <!-- Mobile compact sticky glass header -->
    <app-topbar (menu)="menuOpen.update(toggle)" />

    <!-- Main scrollable content -->
    <main id="main-content" class="main-with-sidebar min-h-dvh pb-10">
      <router-outlet />
    </main>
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
