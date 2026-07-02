import { Routes } from '@angular/router';
import { AuthGuard } from './guards/auth-guard';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { DashboardComponent } from './components/dashboard/dashboard';
import { LayoutComponent } from './components/layout/layout';
import { CamisetasComponent } from './components/camisetas/camisetas';
import { MarcasComponent } from './components/marcas/marcas';
import { UsuariosComponent } from './components/usuarios/usuarios';
import { BoletasComponent } from './components/boletas/boletas';
import { DetallesComponent } from './components/detalles/detalles';
import { EquiposComponent } from './components/equipos/equipos';
import { RolesComponent } from './components/roles/roles';
import { TiposComponent } from './components/tipos/tipos';
import { TiendaComponent } from './components/tienda/tienda';
import { TiendaDetalleComponent } from './components/tienda-detalle/tienda-detalle';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [AuthGuard],
    children: [
      { path: 'dashboard', component: DashboardComponent },
      { path: 'camisetas', component: CamisetasComponent, data: { adminOnly: true } },
      { path: 'tienda', component: TiendaComponent },
      { path: 'tienda/detalle/:id', component: TiendaDetalleComponent },
      { path: 'marcas', component: MarcasComponent, data: { adminOnly: true } },
      { path: 'usuarios', component: UsuariosComponent, data: { adminOnly: true } },
      { path: 'boletas', component: BoletasComponent },
      { path: 'equipos', component: EquiposComponent, data: { adminOnly: true } },
      { path: 'roles', component: RolesComponent, data: { adminOnly: true } },
      { path: 'tipos', component: TiposComponent, data: { adminOnly: true } },
      { path: 'detalles', component: DetallesComponent, data: { adminOnly: true } },
      { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
    ],
  },
  { path: '**', redirectTo: '/login' },
];
