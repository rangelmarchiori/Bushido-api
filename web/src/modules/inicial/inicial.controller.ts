import { Controller, Get, Res } from '@nestjs/common';
import type { Response } from 'express';
import { ApiService } from '../api/api.service';

@Controller()
export class InicialController {
  constructor(private readonly api: ApiService) {}

  @Get()
  async inicial(@Res() res: Response) {
    const eventos = (await this.api.getOuNulo<any[]>('/eventos')) ?? [];
    const atletas = (await this.api.getOuNulo<any[]>('/kohais')) ?? [];
    return res.render('inicial', { ativo: 'inicial', eventos: eventos.length, atletas: atletas.length });
  }
}
