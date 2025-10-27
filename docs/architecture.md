# Arquitetura Alvo e Decisões

## Domínios e Capacidades
- **Lançamentos**: registrar créditos e débitos. Capacidade: input financeiro, validação, publicação de evento.
- **Consolidação**: manter saldo diário. Capacidade: ingestão de eventos, agregação, leitura otimizada.

## Padrão Arquitetural
- **Microserviços + Event-Driven** com Kafka. Trade-off: mais complexidade operacional vs. alto desacoplamento e resiliência.

## Integração
- Produção de `transactions.created` pelo serviço de Lançamentos.
- Consumo no serviço de Consolidação. Upsert por data.

## Escalabilidade
- Partições por chave de data no Kafka. Réplicas horizontais do consumidor.
- DB com índices em `Date`.

## Resiliência
- Idempotência do produtor. Retenção de tópicos para reprocessamento.
- Health checks, readiness e liveness.

## Segurança
- JWT, RBAC por escopo. TLS de borda.
- Segredos via variáveis de ambiente/Key Vault.

## Observabilidade
- Métricas HTTP expostas. Logs estruturados. Tracing pode ser adicionado com OpenTelemetry.

## Custos (estimativa básica)
- Postgres gerenciado pequeno.
- Kafka gerenciado (ou Redpanda). Iniciar com 1 broker para dev, 3 em prod.
- 2 serviços .NET em containers. Autoscaling por CPU/RPS.

## Transição (legado)
- Strangler Fig: publicar eventos a partir do legado e alimentar o novo consolidado, até migrar a escrita.
