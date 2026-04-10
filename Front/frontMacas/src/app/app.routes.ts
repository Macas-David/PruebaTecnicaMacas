import { Routes } from '@angular/router';
import { Login } from './Components/login/login';
import { Dashboard } from './Components/dashboard/dashboard';
import { PeliculaCrud } from './Components/pelicula-crud/pelicula-crud';
import { SalaCrud } from './Components/sala-crud/sala-crud';

export const routes: Routes = [
    {path:"login",component:Login},
    {path:"dashboard",component:Dashboard},
    {path:"peli-crud",component:PeliculaCrud},
    {path:"sala-crud",component:SalaCrud},
    {path:"",redirectTo:"login",pathMatch:'full'}
];
