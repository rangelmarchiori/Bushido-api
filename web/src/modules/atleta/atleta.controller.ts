import { Controller, Get, Res } from '@nestjs/common';
import type { Response } from 'express';
import { ApiService } from '../api/api.service';

@Controller('atletas')
export class AtletaController {
  constructor(private readonly api: ApiService) {}

  @Get()
  async pagina(@Res() res: Response) {
    const lista = (await this.api.getOuNulo<any[]>('/kohais')) ?? [];
    return res.render('atleta/index', { ativo: 'atleta', lista });
  }
}
