import { Controller, Get, Res } from '@nestjs/common';
import type { Response } from 'express';
import { EventoService } from './evento.service';

@Controller('eventos')
export class EventoController {
  constructor(private readonly eventos: EventoService) {}

  @Get()
  async pagina(@Res() res: Response) {
    const lista = (await this.eventos.listar()) ?? [];
    return res.render('evento/index', { ativo: 'evento', lista });
  }
}
