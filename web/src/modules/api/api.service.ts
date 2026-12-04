import { Injectable } from '@nestjs/common';
import { API_URL } from '../../config/api.config';

@Injectable()
export class ApiService {
  private async req<T>(caminho: string, metodo = 'GET', body?: unknown): Promise<T> {
    const res = await fetch(API_URL + caminho, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
    const txt = await res.text();
    if (!res.ok) throw new Error(`API ${res.status}: ${txt.slice(0, 300)}`);
    return (txt ? JSON.parse(txt) : null) as T;
  }
  get<T>(c: string) { return this.req<T>(c); }
  post<T>(c: string, b: unknown) { return this.req<T>(c, 'POST', b); }
  async getOuNulo<T>(c: string): Promise<T | null> {
    try { return await this.get<T>(c); } catch { return null; }
  }
}
