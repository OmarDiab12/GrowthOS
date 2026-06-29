import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'today', pathMatch: 'full' },
  {
    path: 'today',
    loadComponent: () =>
      import('./features/today/placeholder-page').then((m) => m.TodayPlaceholderPage),
  },
  {
    path: 'progress',
    loadComponent: () =>
      import('./features/progress/placeholder-page').then((m) => m.ProgressPlaceholderPage),
  },
  {
    path: 'memory',
    loadComponent: () =>
      import('./features/memory/placeholder-page').then((m) => m.MemoryPlaceholderPage),
  },
  {
    path: 'coach',
    loadComponent: () =>
      import('./features/coach/placeholder-page').then((m) => m.CoachPlaceholderPage),
  },
  {
    path: 'notifications',
    loadComponent: () =>
      import('./features/notifications/placeholder-page').then((m) => m.NotificationsPlaceholderPage),
  },
  {
    path: 'settings',
    loadComponent: () =>
      import('./features/settings/placeholder-page').then((m) => m.SettingsPlaceholderPage),
  },
  { path: '**', redirectTo: 'today' },
];
