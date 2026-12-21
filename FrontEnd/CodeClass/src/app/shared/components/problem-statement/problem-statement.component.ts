import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-problem-statement',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div class="space-y-4">
    @for (block of blocks(); track $index) {
      @if (block.code) {
        <pre
          class="overflow-auto rounded-control border border-borderPrimary bg-surface-card p-4 font-mono text-code-sm text-on-surface whitespace-pre-wrap break-words"
          >{{ block.text }}</pre>
      } @else {
        <p class="whitespace-pre-wrap break-words text-body-md text-on-surface">{{ block.text }}</p>
      }
    }
    @if (image()) {
      <img
        [src]="image()"
        alt="Question illustration"
        class="max-h-80 max-w-full rounded-control object-contain"
      />
    }
  </div>`,
})
export class ProblemStatementComponent {
  readonly description = input.required<string>();
  readonly image = input<string | null>(null);
  protected readonly blocks = computed(() => {
    const text = this.description();
    const blocks: { text: string; code: boolean }[] = [];
    let offset = 0;

    // Render fenced code as text, never as executable HTML.
    for (const match of text.matchAll(/```[^\n`]*\n([\s\S]*?)```/g)) {
      if (match.index > offset) blocks.push({ text: text.slice(offset, match.index), code: false });
      blocks.push({ text: match[1], code: true });
      offset = match.index + match[0].length;
    }

    if (offset < text.length) blocks.push({ text: text.slice(offset), code: false });
    return blocks;
  });
}
