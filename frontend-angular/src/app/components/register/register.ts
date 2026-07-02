import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { LogoComponent } from '../logo/logo';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink, LogoComponent],
  templateUrl: './register.html',
  styleUrls: ['./register.css'],
})
export class RegisterComponent implements OnInit {
  nombre = '';
  email = '';
  password = '';
  error = '';
  success = '';
  loading = false;

  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);

  async ngOnInit() {
  }

  async onSubmit() {
    this.error = '';
    this.success = '';
    this.loading = true;
    try {
      await firstValueFrom(this.api.post('/usuarios', { nombre: this.nombre, email: this.email, password: this.password }));
      this.success = 'Registro exitoso. Redirigiendo...';
      setTimeout(() => this.router.navigate(['/login']), 1500);
    } catch (err: any) {
      this.error = err.error?.message || 'Error al registrarse';
    }
    this.loading = false;
  }
}
