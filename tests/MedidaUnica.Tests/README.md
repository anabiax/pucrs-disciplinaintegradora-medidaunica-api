# MedidaUnica.Tests

Testes automatizados (xUnit) do backend do MedidaÚnica.

## Como adicionar ao projeto

1. Copie a pasta `tests/` para a raiz do repositório, ao lado de `src/`:
   ```
   MedidaUnica.sln
   src/MedidaUnica.Api/
   tests/MedidaUnica.Tests/   <- esta pasta
   ```
2. Adicione o projeto à solution:
   ```bash
   dotnet sln MedidaUnica.sln add tests/MedidaUnica.Tests/MedidaUnica.Tests.csproj
   ```
3. Rode os testes:
   ```bash
   dotnet test
   ```

Não precisa de Docker, PostgreSQL, user-secrets nem variáveis de ambiente: os testes de integração configuram tudo sozinhos.

Se o projeto da API usar `net8.0`, troque `net10.0` por `net8.0` e as versões `10.0.*` dos pacotes Microsoft por `8.0.*` no `.csproj` dos testes.

## O que é testado

**Unitários** (`Unit/`)

| Arquivo | Cobre |
|---|---|
| `CodigoAcessoGeneratorTests` | formato `MU-XXXX-XXXX`, alfabeto de 31 símbolos (sem I, L, O, 0, 1), unicidade em 5.000 execuções, regex de formato |
| `MedidasRequestValidationTests` | faixas da RN03 (limites e valores fora), passo de 0,5 do calçado, no máximo 1 casa decimal, campos obrigatórios, mensagens em português |
| `PasswordHasherTests` | hash BCrypt (não é texto puro, salt diferente, cabe em `VARCHAR(100)`), verificação correta e incorreta, hash nulo |

**Integração** (`Integration/`, com `WebApplicationFactory<Program>`)

| Arquivo | Cobre |
|---|---|
| `FluxoCompletoTests` | cadastro → login → salvar medidas (retorna código) → consultar medidas e código → API pública → excluir → pública retorna 404; novo cadastro após excluir; isolamento entre usuários |
| `AutenticacaoTests` | e-mail duplicado (409), login inválido (401, mesma mensagem para e-mail e senha), cadastro inválido (400), rotas protegidas sem token e com token inválido (401), token após logout (401) |
| `MedidasTests` | medidas fora da faixa (400), calçado fora do passo, mais de 1 casa decimal, campos ausentes, valor não numérico, corpo vazio/inválido, segundo POST (409), `Location` do 201 |
| `ApiPublicaTests` | acesso sem autenticação, resposta sem nome, e-mail ou ID (contrato exato), código com formato inválido (400), inexistente ou removido (404), código em minúsculas |

## Por que EF Core InMemory (e não SQLite) nos testes de integração

- A API é configurada para PostgreSQL (Npgsql). O InMemory troca só o `AppDbContext`, sem depender de SQL específico: o mapeamento usa `numeric(4,1)`, `timestamp with time zone` e `DEFAULT now()`, que o SQLite não trata da mesma forma.
- É rápido e não precisa de arquivo, de conexão aberta nem de Docker, então `dotnet test` roda em qualquer máquina.
- Cada classe de teste recebe um banco com nome único, então os testes não interferem entre si.

**Limitações conhecidas:** o InMemory não aplica índices únicos, chaves estrangeiras nem as restrições `CHECK` do banco. Por isso os testes cobrem a **regra de negócio da API** (409 de e-mail duplicado e de segundo POST, validação das faixas), mas não o caminho de concorrência que depende do índice `UNIQUE` (`UniqueConstraintViolationException`). Esse caminho e as constraints do PostgreSQL só são verificados rodando a API contra o PostgreSQL do `docker-compose`.

Os testes usam o ambiente `Testing` (não `Development`) para que a API não tente aplicar migrations do PostgreSQL ao iniciar.

## Trecho sugerido para o README principal (seção "Como testar")

```markdown
## 5. Como testar

    dotnet test

Os testes unitários cobrem o gerador de código, a validação das faixas e do passo do calçado e o hash de senha.
Os testes de integração (`WebApplicationFactory`) sobem a API em memória com o **EF Core InMemory** no lugar do
PostgreSQL: é rápido, não exige Docker e não depende de SQL específico do Postgres. A limitação é que o InMemory
não aplica índices únicos, chaves estrangeiras e `CHECK`; essas restrições são validadas rodando a API contra o
PostgreSQL do `docker-compose`.
```
