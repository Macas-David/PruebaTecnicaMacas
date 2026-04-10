import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  form:FormGroup;
  errorMessage = '';
  Credenciales = {
    user: 'admin',
    password: 'admin'
  };

 
  constructor(private fb:FormBuilder,private router:Router) {
   this.form = this.fb.group({
    user:['', Validators.required],
    pass:['', Validators.required]
   });
  }

  onLogin(){
    
    setTimeout(() => {
      const { user, password} = this.Credenciales;

      // Validación con credenciales por defecto
      if (user === this.Credenciales.user && 
          password === this.Credenciales.password) {
        
        alert('Inicio de sesión exitoso!');
        localStorage.setItem('isLoggedIn', 'true');
        localStorage.setItem('userEmail', user);
        
        this.router.navigate(['dashboard']); 
        
      } else {
        this.errorMessage = 'Correo o contraseña incorrectos. Usa los datos por defecto.';
      }
    })
  }
}
