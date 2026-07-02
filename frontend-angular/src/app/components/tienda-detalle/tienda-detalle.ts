import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService } from '../../services/api';
import { AuthService } from '../../services/auth';

interface CartItem { idCamiseta: number; nombre: string; talla: string; precio: number; imagenUrl?: string; cantidad: number; }

@Component({
  selector: 'app-tienda-detalle',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './tienda-detalle.html',
  styleUrls: ['./tienda-detalle.css'],
})
export class TiendaDetalleComponent implements OnInit {
  camiseta: any = null;
  todasCamisetas: any[] = [];
  marcas: any[] = [];
  tipos: any[] = [];
  tallas = ['XS', 'S', 'M', 'L', 'XL', 'XXL'];
  cantidad = 1;
  error = '';
  mensaje = '';
  loading = true;
  comprando = false;
  cart: CartItem[] = [];
  showCart = false;
  incrementar() { if (this.cantidad < (this.camiseta?.stock || 0)) this.cantidad++; }
  decrementar() { this.cantidad = Math.max(1, this.cantidad - 1); }
  private api = inject(ApiService);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);
  auth = inject(AuthService);

  async ngOnInit() {
    this.cargarCart();
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) { this.error = 'ID inválido'; this.loading = false; return; }
    try {
      const [todas, marcas, tipos] = await Promise.all([
        firstValueFrom(this.api.get<any[]>('/camisetas')),
        firstValueFrom(this.api.get<any[]>('/marcas')),
        firstValueFrom(this.api.get<any[]>('/tipos')),
      ]);
      this.todasCamisetas = todas;
      this.camiseta = todas.find(c => c.idCamiseta === id) || null;
      this.marcas = marcas;
      this.tipos = tipos;
    } catch { this.error = 'Error al cargar datos'; }
    this.loading = false;
    this.cdr.detectChanges();
  }

  private cargarCart() {
    const saved = localStorage.getItem('tienda_cart');
    if (saved) { try { this.cart = JSON.parse(saved); } catch { this.cart = []; } }
  }

  private guardarCart() {
    localStorage.setItem('tienda_cart', JSON.stringify(this.cart));
  }

  cambiarTalla() { this.buscarCamiseta(); }
  cambiarMarca() { this.buscarCamiseta(); }
  cambiarTipo() { this.buscarCamiseta(); }

  private buscarCamiseta() {
    if (!this.camiseta) return;
    const match = this.todasCamisetas.find(c =>
      c.nombre === this.camiseta.nombre &&
      c.idMarca === this.camiseta.idMarca &&
      c.idTipo === this.camiseta.idTipo &&
      c.talla === this.camiseta.talla
    );
    if (match) this.camiseta = match;
  }

  get nombreMarcaActual() { return this.marcas.find(m => m.idMarca === this.camiseta?.idMarca)?.nombreMarca ?? ''; }
  get nombreTipoActual() { return this.tipos.find(t => t.idTipo === this.camiseta?.idTipo)?.nombreTipo ?? ''; }

  agregarAlCarrito() {
    if (!this.camiseta) return;
    const enCarrito = this.cart.find(i => i.idCamiseta === this.camiseta.idCamiseta);
    const totalSolicitado = this.cantidad + (enCarrito?.cantidad || 0);
    if (totalSolicitado > (this.camiseta.stock || 0)) {
      this.error = `Stock insuficiente: disponible ${this.camiseta.stock}`;
      setTimeout(() => this.error = '', 3000);
      return;
    }
    if (enCarrito) { enCarrito.cantidad += this.cantidad; }
    else { this.cart.push({ idCamiseta: this.camiseta.idCamiseta, nombre: this.camiseta.nombre, talla: this.camiseta.talla, precio: this.camiseta.precio, imagenUrl: this.camiseta.imagenUrl, cantidad: this.cantidad }); }
    this.guardarCart();
    this.mensaje = 'Agregado al carrito';
    setTimeout(() => { this.mensaje = ''; this.cdr.detectChanges(); }, 2000);
    this.cdr.detectChanges();
  }

  quitar(id: number) {
    const idx = this.cart.findIndex(i => i.idCamiseta === id);
    if (idx >= 0) { if (this.cart[idx].cantidad > 1) { this.cart[idx].cantidad--; } else { this.cart.splice(idx, 1); } }
    this.guardarCart();
  }

  eliminarItem(id: number) {
    this.cart = this.cart.filter(i => i.idCamiseta !== id);
    this.guardarCart();
  }

  sumar(item: CartItem) { item.cantidad++; this.guardarCart(); }

  get cartCount() { return this.cart.reduce((s, i) => s + i.cantidad, 0); }
  toggleCart() { this.showCart = !this.showCart; }
  get total() { return this.cart.reduce((s, i) => s + i.precio * i.cantidad, 0); }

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
