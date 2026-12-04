"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __metadata = (this && this.__metadata) || function (k, v) {
    if (typeof Reflect === "object" && typeof Reflect.metadata === "function") return Reflect.metadata(k, v);
};
var __param = (this && this.__param) || function (paramIndex, decorator) {
    return function (target, key) { decorator(target, key, paramIndex); }
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.AtletaController = void 0;
const common_1 = require("@nestjs/common");
const api_service_1 = require("../api/api.service");
let AtletaController = class AtletaController {
    api;
    constructor(api) {
        this.api = api;
    }
    async pagina(res) {
        const lista = (await this.api.getOuNulo('/kohais')) ?? [];
        return res.render('atleta/index', { ativo: 'atleta', lista });
    }
};
exports.AtletaController = AtletaController;
__decorate([
    (0, common_1.Get)(),
    __param(0, (0, common_1.Res)()),
    __metadata("design:type", Function),
    __metadata("design:paramtypes", [Object]),
    __metadata("design:returntype", Promise)
], AtletaController.prototype, "pagina", null);
exports.AtletaController = AtletaController = __decorate([
    (0, common_1.Controller)('atletas'),
    __metadata("design:paramtypes", [api_service_1.ApiService])
], AtletaController);
