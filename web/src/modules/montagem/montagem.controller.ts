import { Controller, Get, Res } from '@nestjs/common';
import type { Response } from 'express';

@Controller('montagem')
export class MontagemController {
  @Get()
  pagina(@Res() res: Response) {
    return res.render('montagem/index', { ativo: 'montagem' });
  }
}
