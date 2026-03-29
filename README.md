# KRT.AccountService

## 🏦 Visão Geral

O **KRT.AccountService** é um microserviço bancário moderno, refatorado com foco em DDD, Clean Code, arquitetura resiliente e pronto para produção. Ele gerencia contas bancárias, com eventos desacoplados, cache inteligente, logging estruturado e integração via RabbitMQ.

---

## 📂 Estrutura do Projeto

```
KRT.AccountService/
├── KRT.AccountService.Domain/         # Domínio: entidades, eventos, value objects
├── KRT.AccountService.Application/    # Aplicação: use cases, mappers, cache keys
├── KRT.AccountService.Infrastructure/ # Infra: repositórios, cache, event bus
├── KRT.AccountService.API/            # API: controllers, middlewares, validators
├── KRT.AccountService.Tests/          # Testes automatizados
├── appsettings.json                   # Configurações
└── KRT.AccountService.sln             # Solution file
```

---

## 🎯 Endpoints REST

```
POST   /api/v1/accounts
GET    /api/v1/accounts
GET    /api/v1/accounts/{id}
PUT    /api/v1/accounts/{id}
DELETE /api/v1/accounts/{id}
```

### Exemplos de Uso

#### Criar Conta
```bash
curl -X POST http://localhost:5000/api/v1/accounts \
  -H "Content-Type: application/json" \
  -d '{"name": "João Silva", "cpf": "52998224725"}'
```

#### Recuperar Conta
```bash
curl -X GET http://localhost:5000/api/v1/accounts/{id}
```

#### Atualizar Conta
```bash
curl -X PUT http://localhost:5000/api/v1/accounts/{id} \
  -H "Content-Type: application/json" \
  -d '{"name": "Novo Nome", "cpf": "39053344705"}'
```

#### Deletar Conta
```bash
curl -X DELETE http://localhost:5000/api/v1/accounts/{id}
```

---

## 🔄 Fluxo Interno (Resumo)

1. **Controller** valida e encaminha requisição
2. **Handler** executa lógica de negócio (invariantes, validações)
3. **Repository** persiste no banco (PostgreSQL)
4. **Cache** (Redis) é consultado/atualizado/invalido
5. **EventMapper** transforma entidade em evento
6. **EventBus** publica evento (RabbitMQ, headers para tracing)
7. **Logging** estruturado em todos os passos críticos

---

## 🏗️ Arquitetura e Práticas

- **DDD**: Entidades, ValueObjects, Domain Events
- **CQRS**: Commands (Create, Update, Delete) vs Queries (GetById, GetAll)
- **Repository Pattern**: Abstração de persistência
- **Cache-Aside**: Read-through com TTL e invalidação
- **Event Sourcing Ready**: Eventos versionados, contratos explícitos
- **Observabilidade**: Logging estruturado, tracing de eventos
- **Error Handling**: Controllers e infra com tratamento robusto
- **Testes**: Handlers testados com mocks de cache/eventos

---

## 🚀 Deploy & Execução

```bash
# Build
$ dotnet build

# Aplicar migrations
$ dotnet ef database update --project KRT.AccountService.Infrastructure

# Executar
$ dotnet run --project KRT.AccountService.API

# API: https://localhost:7001
# Swagger: https://localhost:7001/swagger
```

---

## 🧪 Testes Automatizados

- Testes de handlers (incluindo mocks de cache e eventos)
- Testes de domínio (invariantes, value objects)
- Testes de integração (API, cache, eventos)

Execute:
```bash
$ dotnet test
```

---

## 📊 Observabilidade e Métricas

- **Cache Hit/Miss**: Logs detalhados
- **Event Tracing**: EventId, OccurredOn
- **Database Query Time**: Logs de performance
- **Error Rate**: Logs de exceptions

---

## ✅ Checklist de Produção

- [x] Build compila sem erros
- [x] Testes passam
- [x] Cache e eventos desacoplados
- [x] Logging estruturado
- [x] Documentação completa

**Status:** PRONTO PARA PRODUÇÃO

---
