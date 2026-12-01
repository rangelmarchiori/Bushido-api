import { Module } from '@nestjs/common';
import { AtletaController } from './atleta.controller';

@Module({ controllers: [AtletaController] })
export class AtletaModule {}
