import { Injectable, OnModuleDestroy } from '@nestjs/common';
import { createPool, Pool, PoolConnection } from 'mysql2/promise';
import { dbConfig } from '../../config/db.config';

const camel = (o: any) =>
  Object.fromEntries(
    Object.entries(o).map(([k, v]) => [k.replace(/_([a-z])/g, (_, c) => c.toUpperCase()), v]),
  );

@Injectable()
export class DbService implements OnModuleDestroy {
  private readonly pool: Pool = createPool(dbConfig);

  async lista<T = any>(sql: string, p: any[] = []): Promise<T[]> {
    const [rows] = await this.pool.query(sql, p);
    return (rows as any[]).map(camel) as T[];
  }

  async um<T = any>(sql: string, p: any[] = []): Promise<T | null> {
    return (await this.lista<T>(sql, p))[0] ?? null;
  }

  async exec(sql: string, p: any[] = []) {
    const [r] = await this.pool.query(sql, p);
    return { insertId: (r as any).insertId as number, affected: (r as any).affectedRows as number };
  }

  async transacao<T>(fn: (c: PoolConnection) => Promise<T>): Promise<T> {
    const c = await this.pool.getConnection();
    try {
      await c.beginTransaction();
      const r = await fn(c);
      await c.commit();
      return r;
    } catch (e) {
      await c.rollback();
      throw e;
    } finally {
      c.release();
    }
  }

  onModuleDestroy() { return this.pool.end(); }
}
