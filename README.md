# ⚽ Venta de Camisetas de Fútbol

Sistema completo de e-commerce para venta de camisetas de fútbol, compuesto por una API REST en ASP.NET Core 8, un frontend SPA en Angular 22 y una base de datos SQL Server.

---

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│                    Frontend (Angular 22)                     │
│              http://localhost:4200                           │
├─────────────────────────────────────────────────────────────┤
│                    Backend (ASP.NET Core 8)                  │
│              http://localhost:5025/api                       │
├─────────────────────────────────────────────────────────────┤
│              SQL Server Express (Dapper + SPs)               │
│              futbol_camiseta_db                              │
└─────────────────────────────────────────────────────────────┘
```

**Patrón:** Controller → Service → Repository → Dapper → Stored Procedure → SQL Server

---

## 🗄️ Base de Datos

- **Motor:** SQL Server Express
- **Instancia:** `DESKTOP-6RMDCKT\SQLEXPRESS`
- **Autenticación:** Windows Integrated Security

### Tablas principales

| Tabla | Descripción |
|-------|-------------|
| `roles` | ADMIN / USUARIO |
| `usuarios` | Usuarios con contraseña hasheada |
| `marcas` | Nike, Adidas, Puma, etc. |
| `tipos_camiseta` | LOCAL, VISITA, ENTRENAMIENTO |
| `equipos` | Barcelona, Real Madrid, etc. |
| `camisetas` | Catálogo con precio, stock, talla |
| `boletas` | Cabecera de ventas |
| `detalle_ventas` | Items por boleta con subtotal calculado |

### Seed Data

- **6 marcas**, **3 tipos**, **14 equipos**, **56 camisetas**
- **3 usuarios:** admin@futbol.com / maria@email.com / luis@futbol.com
- **2 boletas** de ejemplo con 3 detalles

> Ejecuta `BD-CAMISETAS-COMPLETO.sql` para crear la base de datos completa con tablas, datos y 44 stored procedures.

---

## 🔧 Backend (.NET 8)

### Tecnologías

| Paquete | Versión |
|---------|---------|
| ASP.NET Core 8 | Web API |
| Dapper | 2.1.79 |
| Microsoft.Data.SqlClient | 7.0.1 |
| JWT Bearer | 8.0.0 |
| Swashbuckle | 10.2.2 |
| PasswordHasher | ASP.NET Core Identity |

### Estructura

```
FutbolCamisetasAPI/
├── Controllers/     → 8 controladores (puntos de entrada HTTP)
├── Services/        → 8 servicios (lógica de negocio)
├── Repositories/    → 8 interfaces + 8 implementaciones (Dapper + SPs)
├── Models/          → 8 clases de dominio
├── DTO/             → 19 DTOs de request/response
└── Program.cs       → Configuración (CORS, JWT, Swagger, DI)
```

### Endpoints

| Método | Ruta | Acceso |
|--------|------|--------|
| `POST /api/usuarios/login` | Login | Público |
| `POST /api/usuarios` | Registro | Público |
| `GET /api/camisetas` | Listar catálogo | Autenticado |
| `GET /api/boletas` | Listar boletas | Autenticado |
| `POST /api/boletas/checkout` | Finalizar compra | Autenticado |
| `CRUD /api/roles, /api/marcas, /api/equipos, /api/tipos, /api/usuarios, /api/detalles` | Admin | ADMIN |
| `POST/PUT/DELETE /api/camisetas` | Admin | ADMIN |

### Autenticación JWT

- Login retorna token con claims: `NameIdentifier`, `Name`, `Email`, `Role`
- Tokens firmados HMAC-SHA256, expiración configurable (7 días por defecto)
- Migración automática de contraseñas legacy a hash

### Ejecutar Backend

```bash
cd FutbolCamisetasAPI/FutbolCamisetasAPI
dotnet run
```

Swagger disponible en `http://localhost:5025/swagger`

---

## 🎨 Frontend (Angular 22)

### Tecnologías

| Paquete | Versión |
|---------|---------|
| Angular | 22.0.0 |
| TypeScript | 6.0 |
| Build | @angular/build 22.0.1 (Vite) |
| Tests | Vitest 4.0.8 + jsdom 28.0.0 |

### Estructura

```
frontend-angular/src/app/
├── services/
│   ├── api.ts          → ApiService (HTTP genérico con JWT)
│   └── auth.ts         → AuthService (login/logout localStorage)
├── guards/
│   └── auth-guard.ts   → Protección de rutas + adminOnly
└── components/         → 13 componentes standalone
    ├── login/          → Inicio de sesión
    ├── register/       → Registro de usuario
    ├── layout/         → Sidebar con navegación por rol
    ├── dashboard/      → Tarjetas con estadísticas
    ├── tienda/         → Grid de camisetas + carrito flotante
    ├── tienda-detalle/ → Vista detalle con selectores dinámicos
    ├── camisetas/      → CRUD admin con filtros
    ├── marcas/         → CRUD admin
    ├── equipos/        → CRUD admin
    ├── usuarios/       → CRUD admin
    ├── roles/          → CRUD admin
    ├── tipos/          → CRUD admin
    ├── boletas/        → Listado y detalle de ventas
    ├── detalles/       → Detalle completo de ventas
    └── logo/           → Logo SVG reutilizable
```

### Rutas

| Ruta | Componente | Acceso |
|------|-----------|--------|
| `/login` | Login | Público |
| `/register` | Register | Público |
| `/dashboard` | Dashboard | Autenticado |
| `/tienda` | Tienda | Autenticado |
| `/tienda/detalle/:id` | TiendaDetalle | Autenticado |
| `/boletas` | Boletas | Autenticado |
| `/camisetas` | Camisetas | ADMIN |
| `/marcas` | Marcas | ADMIN |
| `/equipos` | Equipos | ADMIN |
| `/usuarios` | Usuarios | ADMIN |
| `/roles` | Roles | ADMIN |
| `/tipos` | Tipos | ADMIN |
| `/detalles` | Detalles | ADMIN |

### Funcionalidades del Frontend

- **Login/Registro** con validación y loading state
- **Sidebar** con navegación condicional según rol
- **Dashboard** con tarjetas y estadísticas (conteos, total ventas)
- **Tienda** con grid de productos y estados de stock (verde/amarillo/rojo)
- **Carrito de compras** almacenado en localStorage con modal flotante
- **Checkout** con descuento automático de stock
- **Panel admin** con tablas, modales CRUD, filtros dinámicos
- **Selectores dinámicos** de talla/marca/tipo con búsqueda de variantes
- **Tema oscuro** en sidebar, claro en contenido principal

### Ejecutar Frontend

```bash
cd frontend-angular
npm install
ng serve
```

Disponible en `http://localhost:4200`

---

## 🚀 Guía Rápida

### 1. Base de Datos
Ejecuta `BD-CAMISETAS-COMPLETO.sql` en SQL Server Management Studio.

### 2. Backend
```bash
cd FutbolCamisetasAPI/FutbolCamisetasAPI
dotnet restore
dotnet run
```

### 3. Frontend
```bash
cd frontend-angular
npm install
ng serve
```

### 4. Acceso
- **Admin:** admin@futbol.com / usu123
- **Usuario:** maria@email.com / usu123
- **Usuario:** luis@futbol.com / usu123

---

## 📦 Stack Tecnológico

| Capa | Tecnología |
|------|-----------|
| Backend | C# 12, .NET 8, ASP.NET Core Web API |
| ORM | Dapper 2.1.79 |
| Base de Datos | SQL Server Express |
| Autenticación | JWT Bearer (HMAC-SHA256) |
| Frontend | Angular 22, TypeScript 6, Vite |
| Tests | Vitest 4.0.8 + jsdom |
| Estilos | CSS vanilla con variables CSS |

---

## 📁 Archivos del Proyecto

- `BD-CAMISETAS-COMPLETO.sql` — Script definitivo de base de datos
- `FutbolCamisetasAPI/` — Backend .NET 8 (43 archivos fuente)
- `frontend-angular/` — Frontend Angular 22 (28 archivos fuente)
- `RESUMEN-COMPLETO.txt` — Documentación detallada del proyecto
