import { Component } from '@angular/core';
import { Sala } from '../../Model/Sala';
import { ServCine } from '../../Services/serv-cine';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-sala-crud',
  imports: [ReactiveFormsModule],
  templateUrl: './sala-crud.html',
  styleUrl: './sala-crud.css',
})
export class SalaCrud {
  mensajeValidacion: string = '';
  salas:Sala[]=[];
  formSala!:FormGroup;
  idEditar:number | null = null; 
  editar:boolean=false;
  
  constructor(private miserv:ServCine,private fb:FormBuilder,private router:Router) {
    this.formSala = this.fb.group({
      nombre: ['', Validators.required],
    });
  }
  ngOnInit():void{
    this.cargarSalas();
    
  }

  cargarSalas() {
    this.miserv.getSalas().subscribe(
      (data:Sala[])=>{
        this.salas=data;
    });
  }
guardarSala() {
    if (this.formSala.invalid) return;

    const salaData: Sala = this.formSala.value;

    if (this.editar && this.idEditar) {
      // Actualizar
      this.miserv.actualizarSala(this.idEditar, salaData).subscribe(() => {
        this.resetFormulario();
        this.cargarSalas();
      });
    } else {
      // Crear
      this.miserv.crearSala(salaData).subscribe(() => {
        this.resetFormulario();
        this.cargarSalas();
      });
    }
  }

  eliminarSala(sala: any) {
    if (confirm("¿Eliminar sala?")) {
      this.miserv.eliminarSala(sala.id_sala)
      .subscribe(() => {
        this.cargarSalas();
      });
    }
  }

  iniciarEdit(sala: Sala) {
    this.editar = true;
    this.idEditar = sala.id_sala!;
    this.formSala.patchValue({
      nombre: sala.nombre
    });
  }
  validar(){
    const nombreActual = this.formSala.get('nombre')?.value;

    if (!nombreActual || nombreActual.trim() === '') {
      this.mensajeValidacion = 'Por favor, ingresa un nombre para validar.';
      return;
    }

    this.miserv.validarSala(nombreActual).subscribe({
      next: (respuesta: string) => {
        console.log("Respuesta cruda del backend:", respuesta);
        this.mensajeValidacion = respuesta; 
      },
      error: (err) => {
        console.error("Error al validar:", err);
        this.mensajeValidacion = 'Ocurrió un error al validar la sala en el servidor.';
      }
    });
  }

  resetFormulario() {
    this.formSala.reset();
    this.editar = false;
    this.idEditar = null;
  }
}
