import { Component } from '@angular/core';

@Component({
  selector: 'app-today-placeholder-page',
  template: `
    <section class="max-w-3xl">
      <p class="text-xs font-medium uppercase tracking-wide text-muted">Today</p>
      <h1 class="mt-2 text-2xl font-semibold text-ink">Today's Mission foundation</h1>
      <p class="mt-3 text-sm leading-6 text-muted">
        This placeholder proves routing and shell composition. Mission behavior starts after Sprint 0.
      </p>
    </section>
  `,
})
export class TodayPlaceholderPage {}
