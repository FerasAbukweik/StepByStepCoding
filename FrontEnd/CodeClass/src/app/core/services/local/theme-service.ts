import { Injectable, signal } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly current = signal<Theme>('light');

  readonly theme = this.current.asReadonly();

  setTheme(_theme: Theme): void {
    this.current.set('light');
  }

  toggle(): void {
    this.current.set('light');
  }
}
