import { Injectable, ApplicationRef, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { AuthService } from './auth';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private base = 'http://localhost:5025/api';
  private http = inject(HttpClient);
  private appRef = inject(ApplicationRef);
  private auth = inject(AuthService);

  private getHeaders(): HttpHeaders {
    const token = this.auth.getToken();
    let headers = new HttpHeaders();
    if (token) headers = headers.set('Authorization', `Bearer ${token}`);
    return headers;
  }

  private triggerCd<T>(source: Observable<T>): Observable<T> {
    return source.pipe(finalize(() => setTimeout(() => this.appRef.tick(), 0)));
  }

  get<T>(path: string): Observable<T> {
    return this.triggerCd(this.http.get<T>(`${this.base}${path}`, { headers: this.getHeaders() }));
  }

  getById<T>(path: string, id: number): Observable<T> {
    return this.triggerCd(this.http.get<T>(`${this.base}${path}/${id}`, { headers: this.getHeaders() }));
  }

  post<T>(path: string, body: any): Observable<T> {
    return this.triggerCd(this.http.post<T>(`${this.base}${path}`, body, { headers: this.getHeaders() }));
  }

  put<T>(path: string, id: number, body: any): Observable<T> {
    return this.triggerCd(this.http.put<T>(`${this.base}${path}/${id}`, body, { headers: this.getHeaders() }));
  }

  delete<T>(path: string, id: number): Observable<T> {
    return this.triggerCd(this.http.delete<T>(`${this.base}${path}/${id}`, { headers: this.getHeaders() }));
  }
}
