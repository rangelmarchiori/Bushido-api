import { Controller, Get, Res } from '@nestjs/common';
import type { Response } from 'express';

@Controller('categorias')
export class CategoriaController {
  @Get()
  pagina(@Res() res: Response) {
    return res.render('categoria/index', { ativo: 'categoria' });
  }
}
