import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

interface Equipo { idEquipo: number; nombreEquipo: string; imagenUrl?: string; activo: boolean; }

@Component({
  selector: 'app-equipos',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './equipos.html',
  styleUrls: ['./equipos.css'],
})
export class EquiposComponent implements OnInit {
  items: Equipo[] = [];
  loading = true;
  modalOpen = false;
  modalMode: 'create' | 'edit' = 'create';
  error = '';
  form: Partial<Equipo> = { nombreEquipo: '', imagenUrl: '', activo: true };

  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);

  async ngOnInit() {
    try {
      this.items = await firstValueFrom(this.api.get<Equipo[]>('/equipos')) as Equipo[];
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  openCreate() { this.modalMode = 'create'; this.form = { nombreEquipo: '', imagenUrl: '', activo: true }; this.modalOpen = true; this.error = ''; }

  openEdit(item: Equipo) { this.modalMode = 'edit'; this.form = { ...item }; this.modalOpen = true; this.error = ''; }

  closeModal() { this.modalOpen = false; }

  async onSubmit() {
    this.error = '';
    try {
      if (this.modalMode === 'create') {
        await firstValueFrom(this.api.post('/equipos', this.form));
      } else {
        await firstValueFrom(this.api.put('/equipos', this.form.idEquipo!, this.form));
      }
      this.closeModal();
      this.ngOnInit();
    } catch (err: any) { this.error = err.error?.message || 'Error al guardar'; }
  }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar este equipo?')) return;
    try {
      await firstValueFrom(this.api.delete('/equipos', id));
      this.ngOnInit();
    } catch { this.error = 'Error al eliminar'; }
  }
}
