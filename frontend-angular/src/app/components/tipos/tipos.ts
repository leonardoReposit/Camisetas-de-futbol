import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-tipos',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './tipos.html',
  styleUrls: ['./tipos.css'],
})
export class TiposComponent implements OnInit {
  items: any[] = [];
  loading = true;
  modalOpen = false;
  modalMode: 'create' | 'edit' = 'create';
  error = '';
  form: any = { nombreTipo: 'LOCAL' };
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);

  async ngOnInit() { try { this.items = await firstValueFrom(this.api.get<any[]>('/tipos')) as any[]; } catch {} this.loading = false; this.cdr.detectChanges(); }

  openCreate() { this.modalMode = 'create'; this.form = { nombreTipo: 'LOCAL' }; this.modalOpen = true; this.error = ''; }
  openEdit(item: any) { this.modalMode = 'edit'; this.form = { ...item }; this.modalOpen = true; this.error = ''; }
  closeModal() { this.modalOpen = false; }

  async onSubmit() {
    this.error = '';
    try {
      if (this.modalMode === 'create') await firstValueFrom(this.api.post('/tipos', this.form));
      else await firstValueFrom(this.api.put('/tipos', this.form.idTipo, this.form));
      this.closeModal(); this.ngOnInit();
    } catch (err: any) { this.error = err.error?.message || 'Error'; }
  }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar?')) return;
    try { await firstValueFrom(this.api.delete('/tipos', id)); this.ngOnInit(); } catch { this.error = 'Error al eliminar'; }
  }
}
