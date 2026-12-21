import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { CodeExecutionResultDTO } from '../../../core/DTO/execution/code-execution-result.dto';

@Component({
  selector: 'app-code-execution-panel',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<section
    aria-label="Program execution"
    class="glass-surface flex h-full flex-col gap-4 rounded-card p-5"
  >
    <!-- Top row: Input -->
    <div class="flex flex-col">
      <label class="form-label">
        Program input (stdin)
        <textarea
          class="form-input mt-2 h-28 resize-y font-mono"
          aria-label="Program input"
          [value]="stdin()"
          maxlength="10000"
          [disabled]="running()"
          (input)="updateStdin($event)"
          placeholder="Input passed to the program when it starts"
        ></textarea>
      </label>
    </div>

    <!-- Bottom row: Output -->
    <div
      class="flex min-h-0 flex-1 flex-col border-t glass-divider pt-4"
      aria-live="polite"
    >
      <h3 class="text-sm font-medium text-on-surface">Output</h3>
      <div class="mt-2 flex-1 overflow-y-auto custom-scrollbar">
        @if (running()) {
          <p class="text-body-sm text-text-secondary" role="status">
            Compiling and running code…
          </p>
        } @else if (output(); as result) {
          <p class="font-mono text-xs text-text-muted">
            {{ result.language }} {{ result.version }}
          </p>
          @if (result.compile; as compile) {
            @if (compile.stdout || compile.stderr || compile.exitCode !== 0) {
              <h4 class="mt-3 text-xs font-medium text-on-surface">
                Compilation · exit {{ compile.exitCode ?? '—' }}
              </h4>
              @if (compile.stdout) {
                <pre
                  class="mt-2 max-h-48 overflow-auto whitespace-pre-wrap break-words rounded-control border border-borderSubtle bg-surface-card p-3 font-mono text-code-sm text-on-surface"
                  >{{ compile.stdout }}</pre>
              }
              @if (compile.stderr) {
                <pre
                  class="mt-2 max-h-48 overflow-auto whitespace-pre-wrap break-words rounded-control bg-error-tint p-3 font-mono text-code-sm text-error"
                  >{{ compile.stderr }}</pre>
              }
              @if (compile.message || compile.status) {
                <p class="mt-2 text-body-sm text-warning">
                  {{ compile.message || compile.status }}
                </p>
              }
            }
          }
          @if (result.run; as execution) {
            <pre
              class="mt-2 max-h-72 overflow-auto whitespace-pre-wrap break-words rounded-control border border-borderSubtle bg-surface-card p-3 font-mono text-code-sm text-on-surface"
              >{{ execution.stdout || '(No standard output)' }}</pre>
            @if (execution.stderr) {
              <pre
                class="mt-2 max-h-48 overflow-auto whitespace-pre-wrap break-words rounded-control bg-error-tint p-3 font-mono text-code-sm text-error"
                >{{ execution.stderr }}</pre>
            }
            <p class="mt-2 text-xs text-text-secondary">
              Exit {{ execution.exitCode ?? '—' }}
              @if (execution.wallTimeMilliseconds !== null) {
                · {{ execution.wallTimeMilliseconds }} ms
              }
            </p>
            @if (execution.message || execution.status || execution.signal) {
              <p class="mt-2 text-body-sm text-warning">
                {{ execution.message || execution.status || execution.signal }}
              </p>
            }
          }
        } @else {
          <p class="text-body-sm text-text-muted">
            Run the code to see its output. Execution has time and memory limits.
          </p>
        }
      </div>
    </div>
  </section>`,
})
export class CodeExecutionPanelComponent {
  readonly stdin = model('');
  readonly output = input<CodeExecutionResultDTO | null>(null);
  readonly running = input(false);

  protected updateStdin(event: Event): void {
    this.stdin.set((event.target as HTMLTextAreaElement).value);
  }
}
