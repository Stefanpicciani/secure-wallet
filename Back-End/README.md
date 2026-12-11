# Secure Wallet, API (.NET)

API ASP.NET Core (.NET 10) + EF Core + PostgreSQL para registar despesas por categoria,
agrupadas pelo ciclo mensal de 28 a 27. Pensada para ser chamada pelo agente que lê o grupo
de gastos do WhatsApp, e depois pelo front.

## Estrutura

```
src/
  SecureWallet.Domain          Entidades (Category, Expense), regra do ciclo (BudgetCyclePolicy). Sem dependências.
  SecureWallet.Application     Casos de uso (CategoryService, ExpenseService, CycleService), DTOs,
                               interfaces de repositório e Result<T>. Depende só do Domain.
  SecureWallet.Infrastructure  EF Core + Npgsql: DbContext, configurações, seed, repositórios.
  SecureWallet.Api             Controllers (só traduzem Result para HTTP), middleware, Program.
tests/
  SecureWallet.UnitTests       Domain e Application, com repositórios em memória.
```

Toda a lógica vive no Domain e na Application. Os controllers chamam um serviço e passam o
`Result` por `ToActionResult` / `ToUpsertResult` (em `Api/Extensions/ResultExtensions.cs`).

## Como correr

```bash
cd Back-End
docker compose up -d                       # PostgreSQL em localhost:5432
dotnet tool install --global dotnet-ef     # se ainda não tiveres

# Primeira vez: gerar a migration inicial (não foi gerada no repositório)
dotnet ef migrations add InitialCreate \
  --project src/SecureWallet.Infrastructure \
  --startup-project src/SecureWallet.Api \
  --output-dir Persistence/Migrations

dotnet test
dotnet run --project src/SecureWallet.Api  # aplica as migrations em Development
# http://localhost:5080/openapi/v1.json
```

O ficheiro `src/SecureWallet.Api/SecureWallet.Api.http` tem exemplos de todos os pedidos.

## Ciclo mensal

O ciclo de um mês M vai do dia 28 de M-1 até ao dia 27 de M, inclusive.

| Data do gasto | Ciclo |
|---|---|
| 28/06/2026 | 2026-07 (Julho) |
| 27/07/2026 | 2026-07 (Julho) |
| 28/07/2026 | 2026-08 (Agosto) |
| 28/12/2026 | 2027-01 (Janeiro) |

Dia de início e fuso horário em `appsettings.json` (`Cycle:StartDay`, `Cycle:TimeZoneId`).

## Endpoints

| Método | Rota | Para quê |
|---|---|---|
| GET | `/api/categories?search=` | Listar categorias, busca ignora acentos e maiúsculas |
| GET | `/api/categories/{id}` | Obter categoria |
| POST | `/api/categories` | Criar categoria. 201 se criou, 200 com a existente se o nome já existir |
| GET | `/api/expenses?cycle=yyyy-MM&categoryId=` | Despesas de um ciclo (vigente se omitido) |
| GET | `/api/expenses/{id}` | Obter despesa |
| POST | `/api/expenses` | Criar despesa. 201 se criou, 200 com a existente se `sourceMessageId` repetir, 404 se a categoria não existir |
| GET | `/api/cycles/current` | Ciclo vigente |
| GET | `/api/cycles/for-date/{yyyy-MM-dd}` | Ciclo de uma data |
| GET | `/api/cycles/{yyyy-MM}` | Início e fim de um ciclo |
| GET | `/api/cycles/{yyyy-MM}/summary` | Totais do ciclo, geral e por categoria |

Erros seguem ProblemDetails (`title` = código do erro, ex: `category.not_found`).

### Fluxo esperado do agente

1. `GET /api/categories` para ver as categorias e as descrições.
2. Se nenhuma encaixa, `POST /api/categories` com `"origin": "Agent"`.
3. `POST /api/expenses` com o `categoryId`, a data do recibo em `spentAt` e o id da mensagem
   do WhatsApp em `sourceMessageId`. Reprocessar a mesma mensagem é seguro.

## Segurança

Se `Security:ApiKey` estiver preenchida, todas as rotas `/api` exigem o header `X-Api-Key`.
Em desenvolvimento fica vazia. Guardar a chave em user-secrets (`dotnet user-secrets set Security:ApiKey ...`)
ou variável de ambiente (`Security__ApiKey`), nunca no appsettings commitado. O mesmo vale para a
password do PostgreSQL fora do ambiente local.

## Decisões e suposições desta versão

- **Migration inicial por gerar**: foi escrito sem acesso ao SDK, por isso a migration tem de ser gerada
  com o comando acima. Em Development, `MigrateAsync` aplica-a no arranque.
- **Tabelas e colunas em snake_case** (`expenses.cycle_year`), convenção comum em PostgreSQL.
- **28 pertence ao ciclo seguinte**: 28/jul é Agosto, não Julho.
- **Ciclo guardado na despesa** (`cycle_year`, `cycle_month`), calculado a partir de `spent_at` quando é criada.
  Se o dia de início mudar no futuro, as despesas antigas mantêm o ciclo original.
- **Moeda** padrão EUR. O resumo separa totais por moeda em vez de converter.
- **Categorias únicas por nome normalizado** ("Saúde" = "saude").
- **Concorrência**: violações de índice único (código 23505) viram `UniqueConstraintViolationException`
  e o serviço devolve o registo vencedor, assim duas execuções do agente para a mesma mensagem não falham.
- **Frequência** (`Eventual` / `Recurring`) incluída para alinhar com o campo `frequency` do front.
- **Sem utilizadores**: uma única carteira. Multi-utilizador e itens da fatura ficam para depois.
