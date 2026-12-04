"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.DbService = void 0;
const common_1 = require("@nestjs/common");
const promise_1 = require("mysql2/promise");
const db_config_1 = require("../../config/db.config");
const camel = (o) => Object.fromEntries(Object.entries(o).map(([k, v]) => [k.replace(/_([a-z])/g, (_, c) => c.toUpperCase()), v]));
let DbService = class DbService {
    pool = (0, promise_1.createPool)(db_config_1.dbConfig);
    async lista(sql, p = []) {
        const [rows] = await this.pool.query(sql, p);
        return rows.map(camel);
    }
    async um(sql, p = []) {
        return (await this.lista(sql, p))[0] ?? null;
    }
    async exec(sql, p = []) {
        const [r] = await this.pool.query(sql, p);
        return { insertId: r.insertId, affected: r.affectedRows };
    }
    async transacao(fn) {
        const c = await this.pool.getConnection();
        try {
            await c.beginTransaction();
            const r = await fn(c);
            await c.commit();
            return r;
        }
        catch (e) {
            await c.rollback();
            throw e;
        }
        finally {
            c.release();
        }
    }
    onModuleDestroy() { return this.pool.end(); }
};
exports.DbService = DbService;
exports.DbService = DbService = __decorate([
    (0, common_1.Injectable)()
], DbService);
