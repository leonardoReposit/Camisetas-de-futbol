import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css'],
})
export class DashboardComponent implements OnInit {
  stats: any = null;
  loading = true;
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);
  private router = inject(Router);

  async ngOnInit() {
    try {
      if (this.auth.isAdmin) {
        const [cam, mar, usu, bol] = await Promise.all([
          firstValueFrom(this.api.get<any[]>('/camisetas')),
          firstValueFrom(this.api.get<any[]>('/marcas')),
          firstValueFrom(this.api.get<any[]>('/usuarios')),
          firstValueFrom(this.api.get<any[]>('/boletas')),
        ]);
        const totalVentas = (bol as any[]).reduce((s: number, b: any) => s + (b.total || 0), 0);
        this.stats = {
          camisetas: (cam as any[]).length, marcas: (mar as any[]).length,
          usuarios: (usu as any[]).length, boletas: (bol as any[]).length,
          totalVentas, pagadas: 0,
        };
      } else {
        const userId = this.auth.user?.idUsuario;
        const bol = await firstValueFrom(this.api.get<any[]>(`/boletas?idUsuario=${userId}`));
        const totalVentas = (bol as any[]).reduce((s: number, b: any) => s + (b.total || 0), 0);
        this.stats = {
          camisetas: (bol as any[]).length, boletas: (bol as any[]).length,
          totalVentas, pagadas: 0,
        };
      }
    } catch { this.stats = { camisetas: 0, marcas: 0, usuarios: 0, boletas: 0, totalVentas: 0, pagadas: 0 }; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  navigate(path: string) { this.router.navigate([path]); }
}
