import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';

@Component({
  selector: 'app-usuarios',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './usuarios.html',
  styleUrls: ['./usuarios.css'],
})
export class UsuariosComponent implements OnInit {
  items: any[] = [];
  roles: any[] = [];
  loading = true;
  modalOpen = false;
  modalMode: 'create' | 'edit' = 'create';
  error = '';
  form: any = { idRol: 0, nombre: '', email: '', password: '' };
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);

  async ngOnInit() {
    try {
      const [usuarios, roles] = await Promise.all([
        firstValueFrom(this.api.get<any[]>('/usuarios')),
        firstValueFrom(this.api.get<any[]>('/roles')),
      ]);
      this.items = usuarios as any[];
      this.roles = roles as any[];
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  openCreate() { this.modalMode = 'create'; this.form = { idRol: this.roles[0]?.idRol || 0, nombre: '', email: '', password: '' }; this.modalOpen = true; this.error = ''; }
  openEdit(item: any) { this.modalMode = 'edit'; this.form = { ...item, password: '' }; this.modalOpen = true; this.error = ''; }
  closeModal() { this.modalOpen = false; }

  async onSubmit() {
    this.error = '';
    try {
      if (this.modalMode === 'create') {
        await firstValueFrom(this.api.post('/usuarios', this.form));
      } else {
        const payload = { ...this.form };
        delete payload.password;
        await firstValueFrom(this.api.put('/usuarios', this.form.idUsuario, payload));
      }
      this.closeModal(); this.ngOnInit();
    } catch (err: any) { this.error = err.error?.message || 'Error al guardar'; }
  }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar usuario?')) return;
    try { await firstValueFrom(this.api.delete('/usuarios', id)); this.ngOnInit(); } catch { this.error = 'Error al eliminar'; }
  }
}
