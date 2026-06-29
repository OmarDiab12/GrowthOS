import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

type TodayStatusResponse = {
  message: string;
};

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private readonly http = inject(HttpClient);

  protected readonly apiStatus = signal('API status pending');

  protected readonly navigation = signal([
    { label: 'Today', path: '/today' },
    { label: 'Progress', path: '/progress' },
    { label: 'Memory', path: '/memory' },
    { label: 'Coach', path: '/coach' },
    { label: 'Notifications', path: '/notifications' },
    { label: 'Settings', path: '/settings' },
  ]);

  constructor() {
    this.http.get<TodayStatusResponse>('/api/v1/today').subscribe({
      next: (response) => this.apiStatus.set(response.message),
      error: () => this.apiStatus.set('API not connected'),
    });
  }
}
