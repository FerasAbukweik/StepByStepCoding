import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthService } from '../../../../core/services/data/auth-service';
import { UserRole } from '../../../../core/enums/user-role';
import { UserSelectComponent } from './user-select.component';

describe('UserSelectComponent', () => {
  let http: HttpTestingController;
  let visible: IntersectionObserverCallback;

  beforeEach(() => {
    vi.stubGlobal(
      'IntersectionObserver',
      class {
        constructor(callback: IntersectionObserverCallback) {
          visible = callback;
        }
        observe() {}
        disconnect() {}
      },
    );

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: { user: () => ({ id: 'admin' }) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    http.verify();
  });

  function page(number: number, search = '') {
    return http.expectOne(
      (request) =>
        request.url === '/api/users' &&
        request.params.get('role') === 'Student' &&
        request.params.get('search') === search &&
        request.params.get('page') === String(number) &&
        request.params.get('pageSize') === '20',
    );
  }

  it('loads on open, appends once when visible and stops at the last page', () => {
    const fixture = TestBed.createComponent(UserSelectComponent);
    fixture.componentRef.setInput('role', UserRole.Student);
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    http.expectNone((request) => request.url === '/api/users');

    root.querySelector<HTMLButtonElement>('[aria-expanded]')!.click();
    fixture.detectChanges();
    const intersect = () =>
      visible([{ isIntersecting: true } as IntersectionObserverEntry], {} as IntersectionObserver);
    intersect();
    const items = Array.from({ length: 20 }, (_, id) => ({
      id: String(id),
      fullName: 'Student ' + id,
    }));
    page(1).flush({ items, allItemsCount: 21 });
    fixture.detectChanges();

    intersect();
    intersect();
    page(2).flush({ items: [{ id: '20', fullName: 'Last student' }], allItemsCount: 21 });
    fixture.detectChanges();

    expect(root.querySelectorAll('[aria-pressed]')).toHaveLength(21);
    expect(root.textContent).not.toContain('Load more accounts');
    const selected = vi.fn();
    fixture.componentInstance.selected.subscribe(selected);
    root.querySelectorAll<HTMLButtonElement>('[aria-pressed]')[20].click();
    expect(selected).toHaveBeenCalledWith('20');
  });

  it('cancels an unfinished request and starts a new search at page one', () => {
    const fixture = TestBed.createComponent(UserSelectComponent);
    fixture.componentRef.setInput('role', UserRole.Student);
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    root.querySelector<HTMLButtonElement>('[aria-expanded]')!.click();
    fixture.detectChanges();
    visible([{ isIntersecting: true } as IntersectionObserverEntry], {} as IntersectionObserver);
    const previous = page(1);

    root.querySelector('input')!.value = '  Firas  ';
    root.querySelector('button')!.click();
    expect(previous.cancelled).toBe(true);
    page(1, 'Firas').flush({ items: [], allItemsCount: 0 });
    fixture.detectChanges();
    expect(root.textContent).toContain('No matching accounts.');
  });
});
