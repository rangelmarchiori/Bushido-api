#  Bushido 

Gestão de eventos de karatê: atletas, categorias, inscrições, chaves de **Kata** e **Kumite**, resultados.

**Stack:** ASP.NET Core (.NET 10) · EF Core 9 + MySQL (Pomelo) · AutoMapper · JWT · Swagger . Node.js 

---

## Sobre

Centraliza o fluxo de uma competição — do cadastro do atleta ao campeão da chave — substituindo planilhas por uma API única.

```text
Kohai → Categoria → Evento → Inscrição → Chave (Kata/Kumite) → Resultado
```

O projeto separa controllers (HTTP), services (regras), entities (persistência) e DTOs (contratos), com AutoMapper para o mapeamento e erros padronizados em `{ "mensagem": "..." }`.

---

## Funcionalidades

- **Cadastros** — kohais, categorias (idade, faixa, sexo, faixa de peso), eventos e sexo biológico.
- **Competição** — vínculo evento↔categoria, inscrição de atletas com validação de elegibilidade (ou `forcar=true`), geração de chaves com *seeding* e **byes** automáticos, avanço do vencedor e registro de resultados.
- **Kata** — 5 ou 7 juízes, notas de 5,0 a 10,0, vitória por voto majoritário, sem repetir kata na chave (máx. 5 por competição).
- **Financeiro** — vendas, itens por evento, pagamentos parcelados com confirmação e listagem de pendentes.

---

## Como o chaveamento funciona

1. A chave assume a **próxima potência de 2** (5 atletas → 8 posições).
2. Distribuição por *seeding* (1 vs 8, 4 vs 5, 3 vs 6, 2 vs 7).
3. Posições vazias viram **byes**: o atleta avança automaticamente.
4. Ao concluir uma luta, o vencedor sobe para `ordem / 2` na rodada seguinte.

| Status da luta | Significado |
| --- | --- |
| `Aguardando` | Falta definir um atleta |
| `Pronta` | Confronto definido, resultado pode ser lançado |
| `Concluida` | Resultado registrado (ou bye resolvido) |

---

## Endpoints

| Recurso | Rotas |
| --- | --- |
| Kohais | `GET/POST /kohais` · `GET/PUT/DELETE /kohais/{id}` |
| Categorias | `GET/POST /categorias` · `GET/PUT/DELETE /categorias/{id}` |
| Sexos | `GET /sexos` |
| Eventos | `GET/POST /eventos` · `GET/PUT/DELETE /eventos/{id}` · `GET /eventos/{id}/kohais` |
| Categorias do evento | `GET/POST /eventos/{eventoId}/categorias[/{categoriaId}]` · `DELETE /eventos/{eventoId}/categorias/{categoriaId}` |
| Inscrições | `POST/DELETE /eventos/{eventoId}/kohais/{kohaiId}` · `GET /eventos/{eventoId}/kohais/{kohaiId}/categorias` · `POST/DELETE .../categorias/{categoriaId}?forcar=false` |
| Kata | `GET/POST/DELETE /eventos/{eventoId}/categorias/{categoriaId}/kata` · `PUT .../kata/lutas/{lutaId}` |
| Kumite | `GET/POST/DELETE /eventos/{eventoId}/categorias/{categoriaId}/kumite` · `PUT .../kumite/lutas/{lutaId}` |
| Vendas | `GET/POST /vendas` · `GET/DELETE /vendas/{id}` · `POST /vendas/{id}/pagamentos` |
| Pagamentos | `GET /pagamentos` · `GET /pagamentos/pendentes` · `GET/DELETE /pagamentos/{id}` · `PUT /pagamentos/{id}/confirmar` |

---

## Como rodar

**Pré-requisitos:** .NET SDK 10, MySQL 8.

```bash
git clone https://github.com/rangelmarchiori/Bushido-api.git
cd Bushido-api

# cria schema, tabelas, índices e dados iniciais
mysql -u root -p < bushido.sql

dotnet restore
dotnet run
e run dev (apenas se quiser rodar o node rode na pasta web)

(parte de autenticação ainda não está validando) - vai ser com atualização
---

## Exemplos

```bash
# Inscrever atleta no evento e na categoria
curl -X POST localhost:5001/eventos/1/kohais/1
curl -X POST localhost:5001/eventos/1/kohais/1/categorias/3

# Gerar chave de kata
curl -X POST localhost:5001/eventos/1/categorias/3/kata

# Registrar resultado (5 juízes)
curl -X PUT localhost:5001/eventos/1/categorias/3/kata/lutas/1 \
  -H "Content-Type: application/json" \
  -d '{ "kataA": "Heian Shodan", "kataB": "Bassai Dai",
        "notasA": [8.5, 8.0, 8.5, 9.0, 8.0],
        "notasB": [8.0, 8.5, 8.0, 8.5, 8.0] }'
```

```json
{ "mensagem": "Resultado registrado.", "vencedorLado": "A", "votosA": 5, "votosB": 0, "mediaA": 8.4, "mediaB": 8.2 }
```


## Contribuindo

Fork → branch `feature/minha-feature` → commits → Pull Request. Issues e sugestões são bem-vindas.

## Licença

Sem arquivo de licença no repositório — consulte o autor antes de reutilizar.
