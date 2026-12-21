import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-ambient-blobs',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div
    class="pointer-events-none fixed inset-0 -z-10 overflow-hidden"
    aria-hidden="true"
  >
    <div
      class="absolute -top-32 -left-24 h-96 w-96 rounded-full bg-blob-blue/60 blur-3xl md:h-1/2 md:w-1/2"
    ></div>
    <div
      class="absolute top-1/4 -right-24 h-96 w-96 rounded-full bg-blob-lilac/60 blur-3xl md:h-1/2 md:w-1/2"
    ></div>
    <div
      class="absolute -bottom-24 left-1/3 h-96 w-96 rounded-full bg-blob-mint/60 blur-3xl md:h-1/2 md:w-1/2"
    ></div>
  </div>`,
})
export class AmbientBlobsComponent {}
