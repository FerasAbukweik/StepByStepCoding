import { computed, signal } from '@angular/core';
import { Filters } from '../DTO/common/filters';
import { PageDTO } from '../DTO/common/page.dto';

/** One paged list (for one set of filters) that lives in a service, so it outlives the page that shows it. */
export class PagedScope<T extends { id: string }> {
  readonly items = signal<T[]>([]);
  readonly total = signal(0);
  readonly loaded = signal(false);
  readonly loading = signal(false);
  readonly error = signal('');
  /** True until the first page arrives, then until every item is here. */
  readonly hasMore = computed(() => !this.loaded() || this.items().length < this.total());

  constructor(readonly filters: Filters = {}) {}

  /** Forgets everything, so the next `visible` trigger fetches from page 1 again. */
  reset(): void {
    this.items.set([]);
    this.total.set(0);
    this.loaded.set(false);
    this.error.set('');
  }

  append(page: PageDTO<T>): void {
    const known = new Set(this.items().map((item) => item.id));
    this.items.update((items) => [...items, ...page.items.filter((item) => !known.has(item.id))]);
    this.total.set(page.allItemsCount);
    this.loaded.set(true);
  }

  /** Applies a fresh page 1 without dropping pages the person already scrolled through. */
  refresh(page: PageDTO<T>, pageSize: number): void {
    if (this.items().length <= pageSize) {
      this.items.set(page.items);
    } else {
      const fresh = new Set(page.items.map((item) => item.id));
      this.items.update((items) => [...page.items, ...items.filter((item) => !fresh.has(item.id))]);
    }
    this.total.set(page.allItemsCount);
    this.loaded.set(true);
  }
}

/**
 * All lists a service has loaded, one per filter combination. The unfiltered list is `root`.
 * Items edited or deleted are updated in every list that holds them.
 */
export class ScopeCache<T extends { id: string }> {
  readonly root = new PagedScope<T>();
  private readonly scopes = new Map<string, PagedScope<T>>([['', this.root]]);

  scope(filters: Filters = {}): PagedScope<T> {
    const key = Object.entries(filters)
      .filter(([, value]) => value !== undefined && value !== '')
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([name, value]) => `${name}=${value}`)
      .join('&');
    let scope = this.scopes.get(key);
    if (!scope) {
      scope = new PagedScope<T>(filters);
      this.scopes.set(key, scope);
    }
    return scope;
  }

  /** Lists that already hold data, which are the only ones worth refreshing in the background. */
  loadedScopes(): PagedScope<T>[] {
    return [...this.scopes.values()].filter((scope) => scope.loaded());
  }

  find(id: string): T | undefined {
    for (const scope of this.scopes.values()) {
      const item = scope.items().find((candidate) => candidate.id === id);
      if (item) return item;
    }
    return undefined;
  }

  replace(item: T): void {
    for (const scope of this.scopes.values()) {
      if (scope.items().some((candidate) => candidate.id === item.id)) {
        scope.items.update((items) => items.map((it) => (it.id === item.id ? item : it)));
      }
    }
  }

  remove(id: string): void {
    for (const scope of this.scopes.values()) {
      if (!scope.items().some((candidate) => candidate.id === id)) continue;
      scope.items.update((items) => items.filter((item) => item.id !== id));
      scope.total.update((total) => Math.max(0, total - 1));
    }
  }
}
