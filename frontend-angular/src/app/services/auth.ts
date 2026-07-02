import { Injectable } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private userKey = 'user';
  private tokenKey = 'auth_token';

  constructor(private router: Router) {}

  get user(): any {
    const stored = localStorage.getItem(this.userKey);
    return stored ? JSON.parse(stored) : null;
  }

  get rol(): string {
    return this.user?.nombreRol || this.user?.rol || '';
  }

  get isAdmin(): boolean {
    return this.rol.toUpperCase() === 'ADMIN';
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  login(userData: any, token: string): void {
    localStorage.setItem(this.userKey, JSON.stringify(userData));
    localStorage.setItem(this.tokenKey, token);
    this.router.navigate(['/dashboard']);
  }

  logout(): void {
    localStorage.removeItem(this.userKey);
    localStorage.removeItem(this.tokenKey);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem(this.tokenKey) && !!localStorage.getItem(this.userKey);
  }
}
