import { Component } from '@angular/core';
import { Pelicula } from '../../Model/Pelicula';
import { ServCine } from '../../Services/serv-cine';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-pelicula-crud',
  imports: [FormsModule],
  templateUrl: './pelicula-crud.html',
  styleUrl: './pelicula-crud.css',
})
export class PeliculaCrud {
  peliculas:Pelicula[]=[];
  formPeli!:FormGroup;
  idEditar:number | null = null; 
  editar:boolean=false;
  Buscar: string = '';

  pelicula: Pelicula = {
    nombre: '',
    duracion: 0,
  };

  constructor(private fb:FormBuilder,private serv:ServCine) {
    this.formPeli = this.fb.group({
    nombre:['', Validators.required],
    duracion:['', Validators.required]
   });
  }
  ngOnInit():void{
    this.cargarPeliculas();
  }

  cargarPeliculas(){
    this.serv.getPeliculas().subscribe(
      (data: Pelicula[]) =>{
        this.peliculas= data;
      }
    );
  }

  iniciarEdit(peli:Pelicula){
    console.log("ID:", this.idEditar);
    console.log("PELI:", peli);
    this.idEditar = peli.id_pelicula??null;
    this.formPeli.patchValue(peli);
    this.pelicula = { ...peli };
    this.editar = true;
  }
  crearPelicula(){
    
    if (this.editar) {
      if (this.idEditar === null) {
      console.error("Error: Intentando actualizar sin ID");
      return;
    }
      this.serv.actualizarPelicula(this.idEditar,this.pelicula)
      .subscribe(() => {
        this.resetForm();
        this.cargarPeliculas();
      });
    } else {
      this.serv.crearPelicula(this.pelicula)
      .subscribe(() => {
        //this.resetForm();
        this.cargarPeliculas();
      });
    }
  }
  eliminarpeli(peli: any) {
    if (confirm("¿Eliminar película?")) {
      this.serv.eliminarPelicula(peli.id_pelicula)
      .subscribe(() => {
        this.cargarPeliculas();
      });
    }
  }

  buscarPelicula() {
    if (!this.Buscar || this.Buscar.trim() === '') {
      this.cargarPeliculas();
      return;
    }
    this.serv.buscarPorNombre(this.Buscar.trim()).subscribe({
      next: (data: Pelicula[]) => {
        this.peliculas = data; 
      },
      error: (err) => {
        console.error("Error en la búsqueda:", err);
        this.peliculas = []; 
      }
    });
  }
  resetForm() {
  this.pelicula = {
    nombre: '',
    duracion: 0,
    estado: ''
  };

  this.editar = false;
  this.idEditar = null;
}
}
