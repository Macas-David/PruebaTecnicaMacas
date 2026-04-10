import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ServCine } from '../../Services/serv-cine';

@Component({
  selector: 'app-dashboard',
  //imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit{
  totalPeliculas = 0;
  totalSalas = 0;
  salasDisponibles = 0;

  constructor(private service: ServCine,private cdr:ChangeDetectorRef) {
  }
  ngOnInit(): void {
    this.cargarDashboard();
  }

  cargarDashboard() {
    this.service.getDashboard().subscribe(data => {
      this.totalPeliculas = data.totalPeliculas;
      this.totalSalas = data.totalSalas;
      this.salasDisponibles = data.salasDisponibles;
      this.cdr.detectChanges();
    });
  }

}
