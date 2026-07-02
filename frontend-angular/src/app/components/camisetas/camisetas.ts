import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

interface Camiseta { idCamiseta: number; nombre: string; talla: string; precio: number; stock: number; activo: boolean; imagenUrl?: string; nombreEquipo?: string; nombreMarca?: string; nombreTipo?: string; idEquipo: number; idMarca: number; idTipo: number; }
interface Equipo { idEquipo: number; nombreEquipo: string; imagenUrl?: string; }
interface Marca { idMarca: number; nombreMarca: string; }
interface Tipo { idTipo: number; nombreTipo: string; }

@Component({
  selector: 'app-camisetas',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './camisetas.html',
  styleUrls: ['./camisetas.css'],
})
export class CamisetasComponent implements OnInit {
  items: Camiseta[] = [];
  equipos: Equipo[] = [];
  marcas: Marca[] = [];
  tipos: Tipo[] = [];
  loading = true;
  modalOpen = false;
  modalMode: 'create' | 'edit' = 'create';
  error = '';
  form: Partial<Camiseta> = { nombre: '', talla: 'M', precio: 0, stock: 0, activo: true, idEquipo: 1, idMarca: 1, idTipo: 1, imagenUrl: '' };

  filtroEquipo = '';
  filtroMarca = '';
  filtroTipo = '';
  filtroTalla = '';

  get filteredItems(): Camiseta[] {
    return this.items.filter(i =>
      (!this.filtroEquipo || i.nombreEquipo === this.filtroEquipo) &&
      (!this.filtroMarca || i.nombreMarca === this.filtroMarca) &&
      (!this.filtroTipo || i.nombreTipo === this.filtroTipo) &&
      (!this.filtroTalla || i.talla === this.filtroTalla)
    );
  }

  get equiposUnicos(): string[] { return [...new Set(this.items.map(i => i.nombreEquipo!).filter(Boolean))]; }
  get marcasUnicas(): string[] { return [...new Set(this.items.map(i => i.nombreMarca!).filter(Boolean))]; }
  get tiposUnicos(): string[] { return [...new Set(this.items.map(i => i.nombreTipo!).filter(Boolean))]; }
  get tallasUnicas(): string[] { return [...new Set(this.items.map(i => i.talla).filter(Boolean))]; }

  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);

  async ngOnInit() {
    try {
      const [camisetas, equipos, marcas, tipos] = await Promise.all([
        firstValueFrom(this.api.get<Camiseta[]>('/camisetas')),
        firstValueFrom(this.api.get<Equipo[]>('/equipos')),
        firstValueFrom(this.api.get<Marca[]>('/marcas')),
        firstValueFrom(this.api.get<Tipo[]>('/tipos')),
      ]);
      this.items = camisetas as Camiseta[];
      this.equipos = equipos as Equipo[];
      this.marcas = marcas as Marca[];
      this.tipos = tipos as Tipo[];
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  onEquipoChange(idEquipo: number) {
    const eq = this.equipos.find(e => e.idEquipo === idEquipo);
    if (eq) { this.form.nombre = eq.nombreEquipo; this.form.imagenUrl = eq.imagenUrl || ''; }
  }

  openCreate() { this.modalMode = 'create'; this.form = { nombre: '', talla: 'M', precio: 0, stock: 0, activo: true, idEquipo: 1, idMarca: 1, idTipo: 1, imagenUrl: '' }; this.onEquipoChange(1); this.modalOpen = true; this.error = ''; }

  openEdit(item: Camiseta) { this.modalMode = 'edit'; this.form = { ...item }; this.modalOpen = true; this.error = ''; }

  closeModal() { this.modalOpen = false; }

  async onSubmit() {
    this.error = '';
    try {
      if (this.modalMode === 'create') {
        await firstValueFrom(this.api.post('/camisetas', this.form));
      } else {
        await firstValueFrom(this.api.put('/camisetas', this.form.idCamiseta!, this.form));
      }
      this.closeModal();
      this.ngOnInit();
    } catch (err: any) { this.error = err.error?.message || 'Error al guardar'; }
  }

  async toggleActivo(item: Camiseta) {
    try {
      await firstValueFrom(this.api.put('/camisetas', item.idCamiseta, {
        idMarca: item.idMarca,
        idTipo: item.idTipo,
        nombre: item.nombre,
        talla: item.talla,
        precio: item.precio,
        stock: item.stock,
        imagenUrl: item.imagenUrl ?? '',
        activo: !item.activo,
        idEquipo: item.idEquipo
      }));
      this.ngOnInit();
    } catch { this.error = 'Error al cambiar estado'; }
  }

  async deleteItem(id: number) {
    if (!confirm('¿Eliminar esta camiseta?')) return;
    try {
      await firstValueFrom(this.api.delete('/camisetas', id));
      this.ngOnInit();
    } catch { this.error = 'Error al eliminar'; }
  }
}
