import { Component, signal } from '@angular/core';
import { RouterModule, RouterOutlet } from '@angular/router';
import { NavBar } from './Components/nav-bar/nav-bar';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,NavBar,RouterModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('frontMacas');
}
