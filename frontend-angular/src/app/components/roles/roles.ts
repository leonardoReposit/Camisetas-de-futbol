import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './roles.html',
  styleUrls: ['./roles.css'],
})
export class RolesComponent implements OnInit {
  items: any[] = [];
  loading = true;
  modalOpen = false;
  modalMode: 'create' | 'edit' = 'create';
  error = '';
  form: any = { nombreRol: '' };
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);

  async ngOnInit() { try { this.items = await firstValueFrom(this.api.get<any[]>('/roles')) as any[]; } catch {} this.loading = false; this.cdr.detectChanges(); }

  openCreate() { this.modalMode = 'create'; this.form = { nombreRol: '' }; this.modalOpen = true; this.error = ''; }
  openEdit(item: any) { this.modalMode = 'edit'; this.form = { ...item }; this.modalOpen = true; this.error = ''; }
  closeModal() { this.modalOpen = false; }

  async onSubmit() {
    this.error = '';
    try {
      if (this.modalMode === 'create') await firstValueFrom(this.api.post('/roles', this.form));
      else await firstValueFrom(this.api.put('/roles', this.form.idRol, this.form));
      this.closeModal(); this.ngOnInit();
    } catch (err: any) { this.error = err.error?.message || 'Error'; }
  }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar?')) return;
    try { await firstValueFrom(this.api.delete('/roles', id)); this.ngOnInit(); } catch { this.error = 'Error al eliminar'; }
  }
}
