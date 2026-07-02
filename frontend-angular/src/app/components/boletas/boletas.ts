import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-boletas',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './boletas.html',
  styleUrls: ['./boletas.css'],
})
export class BoletasComponent implements OnInit {
  items: any[] = [];
  loading = true;
  error = '';
  filtroId: string = '';
  filtroFecha: string = '';
  detalleModal = false;
  detalleItems: any[] = [];
  boletaSeleccionada: any = null;
  cargandoDetalle = false;
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);

  async ngOnInit() {
    try {
      const query = this.auth.isAdmin ? '' : '?idUsuario=' + this.auth.user?.idUsuario;
      this.items = await firstValueFrom(this.api.get<any[]>('/boletas' + query)) as any[];
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  async verDetalle(item: any) {
    this.boletaSeleccionada = item;
    this.detalleItems = [];
    this.detalleModal = true;
    this.cargandoDetalle = true;
    this.error = '';
    try {
      this.detalleItems = await firstValueFrom(this.api.get<any[]>(`/detalles/por-boleta/${item.idBoleta}`)) as any[];
    } catch { this.error = 'Error al cargar detalle'; }
    this.cargandoDetalle = false;
    this.cdr.detectChanges();
  }

  cerrarDetalle() { this.detalleModal = false; this.boletaSeleccionada = null; }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar boleta?')) return;
    try { await firstValueFrom(this.api.delete('/boletas', id)); this.ngOnInit(); } catch { this.error = 'Error al eliminar'; }
  }

  get filteredItems() {
    return this.items.filter(i => {
      if (this.filtroId && i.idBoleta !== Number(this.filtroId)) return false;
      if (this.filtroFecha) {
        const fechaItem = i.fechaVenta ? i.fechaVenta.substring(0, 10) : '';
        if (fechaItem !== this.filtroFecha) return false;
      }
      return true;
    });
  }


}
