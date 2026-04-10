import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-nav-bar',
  imports: [],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.css',
})
export class NavBar {
  logeado: boolean = false;

  constructor(private router: Router) {
    this.router.events.subscribe(() => {
      this.logeado = this.router.url !== '/login' && this.router.url !== '/';
    });
  }

  cerrarSesion() {
    this.router.navigate(['/login']);
  }
}
