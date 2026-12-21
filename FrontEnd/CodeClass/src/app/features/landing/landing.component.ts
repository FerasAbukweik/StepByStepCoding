import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/data/auth-service';
import { AmbientBlobsComponent } from '../../shared/components/ambient-blobs/ambient-blobs.component';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { StatusBadgeComponent } from '../../shared/components/status-badge/status-badge.component';

interface FeatureItem {
  icon: string;
  toneClass: string;
  title: string;
  description: string;
}

interface RoleCard {
  icon: string;
  title: string;
  bullets: string[];
  ctaLabel: string;
}

@Component({
  selector: 'app-landing',
  imports: [RouterLink, AmbientBlobsComponent, IconComponent, StatusBadgeComponent],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LandingComponent {
  private readonly destroyRef = inject(DestroyRef);
  protected readonly auth = inject(AuthService);
  protected readonly signedIn = computed(() => !!this.auth.user());
  protected readonly primaryLink = computed(() => (this.signedIn() ? '/' : '/login'));
  protected readonly primaryLabel = computed(() => (this.signedIn() ? 'Open dashboard' : 'Sign in'));
  protected readonly heroScroll = signal(0);

  constructor() {
    this.auth.me({ silent: true }).pipe(takeUntilDestroyed()).subscribe({
      error: () => {},
    });

    if (typeof window !== 'undefined') {
      let frameId: number | null = null;
      const updateScroll = () => {
        frameId = null;
        this.heroScroll.set(Math.min(Math.max(window.scrollY / 500, 0), 1));
      };
      const onScroll = () => {
        if (frameId === null) {
          frameId = window.requestAnimationFrame(updateScroll);
        }
      };

      updateScroll();
      window.addEventListener('scroll', onScroll, { passive: true });
      this.destroyRef.onDestroy(() => {
        window.removeEventListener('scroll', onScroll);
        if (frameId !== null) window.cancelAnimationFrame(frameId);
      });
    }
  }

  protected readonly features: FeatureItem[] = [
    {
      icon: 'cast_for_education',
      toneClass: 'bg-error-tint text-error',
      title: 'Live lectures',
      description: 'Join your instructor and follow the code in real time.',
    },
    {
      icon: 'timer',
      toneClass: 'bg-ios-blue-tint text-ios-blue-hover',
      title: 'Coding exams',
      description: 'Timed exams with a built-in editor and instant saving.',
    },
    {
      icon: 'fact_check',
      toneClass: 'bg-success-tint text-success',
      title: 'Fair grading',
      description: 'Instructors review each submission and give marks with feedback.',
    },
    {
      icon: 'folder_code',
      toneClass: 'bg-warning-tint text-warning',
      title: 'Personal workspace',
      description: 'A private place to practice, saved to your account.',
    },
  ];

  protected readonly steps = [
    'Join your section',
    'Attend and practice',
    'Take exams and see your marks',
  ];

  protected readonly roles: RoleCard[] = [
    {
      icon: 'school',
      title: 'For students',
      bullets: [
        'Follow live lecture code without losing your place',
        'Practice freely in a personal, auto-saved workspace',
        'Take timed exams and read clear grading feedback',
      ],
      ctaLabel: 'Sign in as a student',
    },
    {
      icon: 'co_present',
      title: 'For instructors',
      bullets: [
        'Manage course sections, lectures, and starter files',
        'Schedule timed coding exams with automatic collection',
        'Review student code and leave inline marks and notes',
      ],
      ctaLabel: 'Sign in as an instructor',
    },
  ];
}
