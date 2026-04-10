import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Pelicula } from '../Model/Pelicula';
import { Sala } from '../Model/Sala';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class ServCine {
  private peliurl = "http://localhost:5045/api/cine";
  private salaurl = "http://localhost:5045/api/cine/salas"
  private dashurl = "http://localhost:5045/api/cine";
  
  
  constructor(private http:HttpClient) {
  }

  getPeliculas(): Observable<Pelicula[]> {
    return this.http.get<Pelicula[]>(this.peliurl);
  }

  getPelicula(id: number): Observable<Pelicula> {
    return this.http.get<Pelicula>(`${this.peliurl}/${id}`);
  }

  crearPelicula(pelicula: Pelicula): Observable<any> {
    return this.http.post(this.peliurl, pelicula);
  }

  actualizarPelicula(id:number, pelicula: Pelicula): Observable<any> {
    return this.http.put(`${this.peliurl}/${id}`, pelicula);
  }

  eliminarPelicula(id: number): Observable<any> {
    return this.http.delete(`${this.peliurl}/${id}`);
  }
  //SERVICIOS DE SALAS
  getSalas(): Observable<Sala[]> {
    return this.http.get<Sala[]>(this.salaurl);
  }

  crearSala(sala: Sala): Observable<any> {
    return this.http.post(this.salaurl, sala);
  }

  actualizarSala(id:number, sala: Sala): Observable<any> {
    return this.http.put(`${this.salaurl}/${id}`, sala);
  }

  eliminarSala(id: number): Observable<any> {
    return this.http.delete(`${this.salaurl}/${id}`);
  }

//SERVICIOS ESPECIALES
  buscarPorNombre(nombre: string): Observable<Pelicula[]> {
    return this.http.get<Pelicula[]>(`${this.peliurl}/buscar?nombre=${nombre}`);
  }

  obtenerPorFecha(fecha: string): Observable<any> {
    return this.http.get(`${this.peliurl}/por-fecha?fecha=${fecha}`);
  }

  validarSala(nombreSala: string): Observable<string> {
    return this.http.get(`${this.peliurl}/validar-sala?nombreSala=${nombreSala}`, { responseType: 'text' });
  }

  getDashboard(): Observable<any> {
    return this.http.get(`${this.dashurl}/dashboard`);
  }
}
