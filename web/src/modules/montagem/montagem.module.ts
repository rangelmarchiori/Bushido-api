import { Module } from '@nestjs/common';
import { MontagemController } from './montagem.controller';

@Module({ controllers: [MontagemController] })
export class MontagemModule {}
