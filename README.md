# Instruções para rodar o projeto

1. **Pré-requisitos:**
   - Docker e Docker Compose instalados
   - .NET 8 SDK instalado (opcional, para rodar/testar localmente)

2. **Subir infraestrutura e API:**
   ```bash
   docker-compose up --build
   ```
   A API estará disponível em http://localhost:5000

3. **Swagger:**
   - Acesse http://localhost:5000/swagger para explorar e testar a API

4. **Health checks:**
   - Acesse http://localhost:5000/health para verificar o status dos serviços

5. **Rodar testes unitários:**
   ```bash
   dotnet test
   ```

6. **Credenciais dos serviços:**
   - PostgreSQL: `postgres:postgres` (banco: accounts)
   - Redis: sem senha (porta 6379)
   - RabbitMQ: guest/guest (porta 15672 para UI)

7. **Exemplos de requests:**
   - Veja o arquivo `requests-examples.md`

8. **Observações:**
   - O projeto segue Clean Architecture, DDD, SOLID e práticas de mercado financeiro.
   - Logs disponíveis no console via Serilog.
   - Tratamento global de erros e validação robusta.
