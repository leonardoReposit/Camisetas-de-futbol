import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

interface CartItem { idCamiseta: number; nombre: string; talla: string; precio: number; imagenUrl?: string; cantidad: number; }

@Component({
  selector: 'app-tienda',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './tienda.html',
  styleUrls: ['./tienda.css'],
})
export class TiendaComponent implements OnInit {
  camisetas: any[] = [];
  cart: CartItem[] = [];
  loading = true;
  comprando = false;
  error = '';
  mensaje = '';
  showCart = false;
  private api = inject(ApiService);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);

  async ngOnInit() {
    this.cargarCart();
    try {
      this.camisetas = await firstValueFrom(this.api.get<any[]>('/camisetas'));
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  private cargarCart() {
    const saved = localStorage.getItem('tienda_cart');
    if (saved) { try { this.cart = JSON.parse(saved); } catch { this.cart = []; } }
  }

  get cartCount() { return this.cart.reduce((s, i) => s + i.cantidad, 0); }
  toggleCart() { this.showCart = !this.showCart; }
  get total() { return this.cart.reduce((s, i) => s + i.precio * i.cantidad, 0); }

  eliminarItem(id: number) {
    this.cart = this.cart.filter(i => i.idCamiseta !== id);
    localStorage.setItem('tienda_cart', JSON.stringify(this.cart));
  }

  async confirmar() {
    if (this.cart.length === 0) return;
    this.comprando = true;
    this.error = '';
    this.mensaje = '';
    try {
      const res: any = await firstValueFrom(this.api.post('/boletas/checkout', {
        idUsuario: this.auth.user?.idUsuario,
        items: this.cart.map(i => ({ idCamiseta: i.idCamiseta, cantidad: i.cantidad, precioUnit: i.precio }))
      }));
      this.mensaje = `¡Compra exitosa! N° boleta: ${res.idBoleta || res.IdBoleta}`;
      this.cart = [];
      localStorage.removeItem('tienda_cart');
      this.showCart = false;
    } catch (err: any) { this.error = err.error?.message || 'Error al realizar la compra'; }
    this.comprando = false;
    this.cdr.detectChanges();
  }
}
