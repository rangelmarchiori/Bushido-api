import { Injectable } from '@nestjs/common';
import { ApiService } from '../api/api.service';

@Injectable()
export class EventoService {
  constructor(private readonly api: ApiService) {}
  listar() { return this.api.getOuNulo<any[]>('/eventos'); }
}
