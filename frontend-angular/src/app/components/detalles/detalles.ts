import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-detalles',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './detalles.html',
  styleUrls: ['./detalles.css'],
})
export class DetallesComponent implements OnInit {
  items: any[] = [];
  loading = true;
  error = '';
  filtroBoleta = '';
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);

  async ngOnInit() {
    const timeout = setTimeout(() => { this.loading = false; this.error = 'Tiempo de espera agotado'; this.cdr.detectChanges(); }, 10000);
    try {
      this.items = await firstValueFrom(this.api.get<any[]>('/detalles')) as any[];
    } catch (e: any) {
      this.error = 'Error al cargar datos';
    }
    clearTimeout(timeout);
    this.loading = false;
    this.cdr.detectChanges();
  }

  async filtrarPorBoleta() {
    if (!this.filtroBoleta) return;
    this.loading = true;
    try {
      this.items = await firstValueFrom(this.api.get<any[]>(`/detalles/por-boleta/${this.filtroBoleta}`)) as any[];
    } catch { this.error = 'Error al filtrar'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  limpiarFiltro() {
    this.filtroBoleta = '';
    this.ngOnInit();
  }
}
