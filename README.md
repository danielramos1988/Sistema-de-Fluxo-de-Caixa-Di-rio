# Cashflow Solution (.NET 8, C#, Kafka, PostgreSQL)

Arquitetura orientada a eventos para controle de lançamentos e consolidação diária.

## Stack
- .NET 8 (ASP.NET Core Web API)
- PostgreSQL 16
- Kafka (Confluent)
- Swagger, Health Checks, Prometheus métricas básicas

## Serviços
- **TransactionsService**: CRUD mínimo de lançamentos. Publica `transactions.created`.
- **DailySummaryService**: Consome eventos e mantém o saldo consolidado por dia. Exponibiliza REST para consulta.

## Como rodar (docker)
```bash
docker compose up --build
```

Endpoints:
- Swagger Transactions: http://localhost:8080/swagger
- Swagger DailySummary: http://localhost:8081/swagger
- Health: `/health` em ambos
- Métricas Prometheus: `/metrics`

### Exemplo de uso
Criar lançamento (crédito de 100.00 no dia de hoje):
```bash
curl -X POST http://localhost:8080/api/transactions   -H "Content-Type: application/json"   -d '{"date":"2025-10-27","amount":100.00,"type":1,"description":"Venda"}'
```
Consultar consolidado de hoje:
```bash
curl http://localhost:8081/api/summaries/2025-10-27
```

> Observação: `type` = 1 (Credit) ou -1 (Debit). O consumidor soma valores já com o sinal.

## Testes
Dentro de cada projeto de testes:
```bash
dotnet test
```

## Decisões de arquitetura
- **Assíncrono via Kafka** garante desacoplamento: se o consolidado cair, o controle de lançamentos segue operando e os eventos são reprocessados ao voltar.
- **Escalabilidade**: escale `DailySummaryService` horizontalmente com partições de tópico por data. `TransactionsService` é stateless (fora DB).
- **Resiliência**: `EnableIdempotence` no produtor e commit automático no consumidor. Use DLQ e retry em produção (ver evolução).
- **Persistência**: dois bancos separados por bounded context para isolamento.
- **Observabilidade**: métricas HTTP expostas. Pode plugar Prometheus e Grafana.

## Requisitos não funcionais atendidos
- Independência entre serviços garantida por fila Kafka.
- Pico: 50 RPS no consolidado. Escale réplicas do consumidor e aumente partições do tópico. Aceite até 5% de perda sob pressão extrema ajustando `acks`, `retries` e retenção.

## Estrutura
```
src/
  TransactionsService/
  DailySummaryService/
tests/
  TransactionsService.Tests/
  DailySummaryService.Tests/
docs/
  architecture.md
docker-compose.yml
```

## Segurança
- Adicionar JWT + HTTPS com proxy TLS em produção (Nginx/Ingress). Políticas de RBAC por escopo. (Ver docs/architecture.md).

## Futuro
- Retry com backoff, DLQ, idempotência por chave de dedup.
- Particionamento por `Date`.
- Cache para leitura de consolidados quentes (Redis).
```)
