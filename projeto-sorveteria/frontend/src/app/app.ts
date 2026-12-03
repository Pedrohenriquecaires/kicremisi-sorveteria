import { Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app.html',
})
export class App {
  protected readonly mobileOpen = signal(false);

  protected closeMenu(): void {
    this.mobileOpen.set(false);
  }

  protected toggleMenu(): void {
    this.mobileOpen.update((open) => !open);
  }
}
