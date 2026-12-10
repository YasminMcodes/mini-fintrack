import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import type { Transaction } from './models/transaction';


@Component({
  imports: [RouterOutlet,RouterLink ],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('fintrack-web');

}
