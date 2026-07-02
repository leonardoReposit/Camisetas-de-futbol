import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';
import { LogoComponent } from '../logo/logo';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink, LogoComponent],
  templateUrl: './login.html',
  styleUrls: ['./login.css'],
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  loading = false;

  private api = inject(ApiService);
  private auth = inject(AuthService);
  private router = inject(Router);

  async onSubmit() {
    this.error = '';
    this.loading = true;
    try {
      const res: any = await firstValueFrom(
        this.api.post('/usuarios/login', { email: this.email, password: this.password })
      );
      this.auth.login({ idUsuario: res.idUsuario, nombre: res.nombre, email: res.email, nombreRol: res.nombreRol }, res.token);
    } catch (e: any) {
      const msg = e.error?.mensaje || '';
      this.error = msg || 'Email o contraseña incorrectos';
    }
    this.loading = false;
  }
}
