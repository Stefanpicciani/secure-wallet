# Secure Wallet, API (.NET)

API ASP.NET Core (.NET 10) + EF Core para registar despesas por categoria, agrupadas pelo
ciclo mensal de 28 a 27. Pensada para ser chamada pelo agente que lê o grupo de gastos do
WhatsApp, e depois pelo front.

## Como correr

```bash
cd Back-End
dotnet test
dotnet run --project src/SecureWallet.Api
# http://localhost:5080/openapi/v1.json
```

Em Development a base SQLite (`securewallet.db`) é criada no arranque, já com 10 categorias iniciais.
O ficheiro `src/SecureWallet.Api/SecureWallet.Api.http` tem exemplos de todos os pedidos.

## Ciclo mensal

O ciclo de um mês M vai do dia 28 de M-1 até ao dia 27 de M, inclusive.

| Data do gasto | Ciclo |
|---|---|
| 28/06/2026 | 2026-07 (Julho) |
| 27/07/2026 | 2026-07 (Julho) |
| 28/07/2026 | 2026-08 (Agosto) |
| 28/12/2026 | 2027-01 (Janeiro) |

O dia de início e o fuso horário estão em `appsettings.json` (`Cycle:StartDay`, `Cycle:TimeZoneId`).
Toda a regra está em `Cycles/CycleCalculator.cs`, coberta por testes.

## Endpoints

| Método | Rota | Para quê |
|---|---|---|
| GET | `/api/categories?search=` | Listar categorias, busca ignora acentos e maiúsculas |
| GET | `/api/categories/{id}` | Obter categoria |
| POST | `/api/categories` | Criar categoria. Se o nome já existir devolve 200 com a existente |
| GET | `/api/expenses?cycle=yyyy-MM&categoryId=` | Despesas de um ciclo (vigente se omitido) |
| GET | `/api/expenses/{id}` | Obter despesa |
| POST | `/api/expenses` | Criar despesa. `sourceMessageId` repetido devolve 200 com a existente |
| GET | `/api/cycles/current` | Ciclo vigente |
| GET | `/api/cycles/for-date/{yyyy-MM-dd}` | Ciclo de uma data |
| GET | `/api/cycles/{yyyy-MM}` | Início e fim de um ciclo |
| GET | `/api/cycles/{yyyy-MM}/summary` | Totais do ciclo, geral e por categoria |

### Fluxo esperado do agente

1. `GET /api/categories` para ver as categorias e as descrições.
2. Se nenhuma encaixa, `POST /api/categories` com `"origin": "Agent"`.
3. `POST /api/expenses` com o `categoryId`, a data do recibo em `spentAt` e o id da mensagem
   do WhatsApp em `sourceMessageId`. Reprocessar a mesma mensagem é seguro.

## Segurança

Se `Security:ApiKey` estiver preenchida, todas as rotas `/api` exigem o header `X-Api-Key`.
Em desenvolvimento fica vazia. Guardar a chave em user-secrets ou variável de ambiente
(`Security__ApiKey`), nunca no appsettings commitado.

## Decisões e suposições desta primeira versão

- **SQLite** para arrancar sem instalar nada. O provider troca-se numa linha em `Program.cs`
  (SQL Server ou PostgreSQL). Como o SQLite não soma `decimal` no servidor, o resumo agrega em memória.
- **Sem migrations ainda**: usa `EnsureCreated` em Development. Quando o provider final estiver escolhido:
  `dotnet ef migrations add Initial --project src/SecureWallet.Api` e trocar por `Database.Migrate()`.
- **28 pertence ao ciclo seguinte**: 28/jul é Agosto, não Julho.
- **Ciclo guardado na despesa** (`CycleYear`, `CycleMonth`), calculado a partir de `SpentAt` no momento
  em que é criada. Se o dia de início mudar no futuro, as despesas antigas mantêm o ciclo original.
- **Moeda** padrão EUR. O resumo separa totais por moeda em vez de converter.
- **Categorias únicas por nome normalizado** ("Saúde" = "saude"), assim o agente não cria duplicados.
- **Frequência** (`Eventual` / `Recurring`) incluída para alinhar com o campo `frequency` do front.
- **Sem utilizadores**: uma única carteira. Multi-utilizador e itens da fatura ficam para depois.
