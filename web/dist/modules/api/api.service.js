"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.ApiService = void 0;
const common_1 = require("@nestjs/common");
const api_config_1 = require("../../config/api.config");
let ApiService = class ApiService {
    async req(caminho, metodo = 'GET', body) {
        const res = await fetch(api_config_1.API_URL + caminho, {
            method: metodo,
            headers: { 'Content-Type': 'application/json' },
            body: body === undefined ? undefined : JSON.stringify(body),
        });
        const txt = await res.text();
        if (!res.ok)
            throw new Error(`API ${res.status}: ${txt.slice(0, 300)}`);
        return (txt ? JSON.parse(txt) : null);
    }
    get(c) { return this.req(c); }
    post(c, b) { return this.req(c, 'POST', b); }
    async getOuNulo(c) {
        try {
            return await this.get(c);
        }
        catch {
            return null;
        }
    }
};
exports.ApiService = ApiService;
exports.ApiService = ApiService = __decorate([
    (0, common_1.Injectable)()
], ApiService);
