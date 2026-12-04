imports: [DbModule, ApiModule, EventoModule, AtletaModule, CategoriaModule, MontagemModule, VendaModule, PagamentoModule],
import { Module } from '@nestjs/common';
import { ApiModule } from './modules/api/api.module';
import { EventoModule } from './modules/evento/evento.module';
import { AtletaModule } from './modules/atleta/atleta.module';
import { CategoriaModule } from './modules/categoria/categoria.module';
import { MontagemModule } from './modules/montagem/montagem.module';
import { InicialController } from './modules/inicial/inicial.controller';

@Module({
  imports: [ApiModule, EventoModule, AtletaModule, CategoriaModule, MontagemModule],
  controllers: [InicialController],
})
export class AppModule {}
