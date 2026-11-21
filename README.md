# MedidaÚnica — API (backend)

Backend do **MedidaÚnica**, projeto da disciplina integradora de Desenvolvimento de Projetos (Análise e Desenvolvimento de Sistemas, PUCRS Online) — **Fase 1**.

O consumidor cadastra **uma única vez** suas medidas (busto, tórax, cintura, quadril, coxa e número do calçado) e recebe um **código de acesso** aleatório no formato `MU-XXXX-XXXX`. Em qualquer e-commerce parceiro, ele informa o código e a loja consulta as medidas por uma **API pública**, sem acesso a dados pessoais.

> **Importante:** o front-end React do MedidaÚnica (repositório `medidaunica-frontend`) consome esta API diretamente do navegador. Para que ele seja utilizável, **esta API precisa estar rodando em `localhost`** (porta `7080`, conforme o passo 5 abaixo) e o front deve ser aberto em `http://localhost:5173`, a origem liberada no CORS em Development. Sem a API no ar, o front não consegue cadastrar, autenticar nem salvar medidas.

## 1. Tecnologias e versões

| Item | Versão / pacote |
|---|---|
| .NET (LTS) | **.NET 10** (`net10.0`) |
| ASP.NET Core Web API | 10.x |
| Entity Framework Core + Npgsql | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.x |
| Autenticação | `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.x |
| Hash de senha | `BCrypt.Net-Next` 4.0.3 |
| OpenAPI/Swagger | `Swashbuckle.AspNetCore` 6.9.0 |
| Banco de dados | PostgreSQL 17 (Docker) |

## 2. Pré-requisitos

- SDK do .NET 10 (`dotnet --version`)
- Docker (com Docker Compose)
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

## 3. Como executar

```bash
# 1) Clonar e entrar na pasta
git clone https://github.com/anabiax/pucrs-disciplinaintegradora-medidaunica-api.git
cd pucrs-disciplinaintegradora-medidaunica-api
git checkout feature/fase-1

# 2) Subir o PostgreSQL
docker compose up -d

# 3) Configurar os segredos (user-secrets; nada disso vai para o Git)
cd src/MedidaUnica.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=medidaunica;Username=medidaunica;Password=medidaunica_dev"
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 })))     

cd ../..

# 4) Gerar a migration inicial (apenas na primeira vez) e aplicar no banco
dotnet ef migrations add Inicial --project src/MedidaUnica.Api --output-dir Data/Migrations
dotnet ef database update --project src/MedidaUnica.Api

# 5) Rodar a API
dotnet run --project src/MedidaUnica.Api

# Deixe este terminal aberto: o front só funciona enquanto a API estiver rodando.

```

Abra **https://localhost:7080/swagger**.

Observações:

- **Chave JWT no PowerShell:** `dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 })))`. Qualquer texto com 32+ caracteres serve.
- **Migration:** como o arquivo da migration depende do EF CLI, ele é gerado no passo 4. Depois de gerado, versione a pasta `Data/Migrations`.
- Em **Development**, a API também aplica as migrations ao iniciar (`Database:ApplyMigrationsOnStartup`). Em outros ambientes, aplique-as explicitamente com `dotnet ef database update`.
- Se a porta 5432 já estiver ocupada por outro PostgreSQL, altere o mapeamento de portas no `docker-compose.yml` e a porta na connection string.
- HTTPS local: se o navegador reclamar do certificado, rode `dotnet dev-certs https --trust`.

### Usando o Swagger com autenticação

1. `POST /api/v1/auth/cadastro` para criar a conta.
2. `POST /api/v1/auth/login` e copie o `token` da resposta.
3. Clique em **Authorize**, cole **apenas o token** e confirme.
4. Use os endpoints de `/api/v1/me/...`. O endpoint `GET /api/v1/medidas/{codigo}` é público.

## 4. Variáveis de configuração

Em desenvolvimento use `dotnet user-secrets`; em outros ambientes, variáveis de ambiente (o `__` representa `:`).

| Chave | Variável de ambiente | Descrição | Padrão |
|---|---|---|---|
| `ConnectionStrings:Default` | `ConnectionStrings__Default` | Connection string do PostgreSQL (**obrigatória**) | — |
| `Jwt:Key` | `Jwt__Key` | Chave de assinatura do JWT, mínimo de 32 caracteres (**obrigatória**) | — |
| `Jwt:Issuer` | `Jwt__Issuer` | Emissor do token | `MedidaUnica.Api` |
| `Jwt:Audience` | `Jwt__Audience` | Audiência do token | `MedidaUnica.Web` |
| `Jwt:ExpirationMinutes` | `Jwt__ExpirationMinutes` | Validade do token, em minutos | `60` |
| `Cors:AllowedOrigins` | `Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`… | Origens permitidas do front-end React | vazio (Development: `http://localhost:5173` e `http://localhost:3000`) |
| `Database:ApplyMigrationsOnStartup` | `Database__ApplyMigrationsOnStartup` | Aplica migrations ao iniciar (só tem efeito em Development) | `false` (Development: `true`) |

A API não inicia sem `ConnectionStrings:Default` e `Jwt:Key` e informa qual configuração falta.

## 5. Como testar

```bash
BASE=http://localhost:7080/api/v1
curl -s -X POST $BASE/auth/cadastro -H 'Content-Type: application/json' \
  -d '{"nome":"Ana","email":"ana@email.com","senha":"senhaSegura123"}'
TOKEN=$(curl -s -X POST $BASE/auth/login -H 'Content-Type: application/json' \
  -d '{"email":"ana@email.com","senha":"senhaSegura123"}' | sed -E 's/.*"token":"([^"]+)".*/\1/')
curl -s -X POST $BASE/me/medidas -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"busto":92.0,"torax":88.0,"cintura":74.0,"quadril":100.5,"coxa":58.0,"numeroCalcado":37.5}'
```

## 6. Documentação desta fase

### 6.1 Requisitos funcionais

| ID | Requisito | Endpoint |
|---|---|---|
| RF01 | Cadastro de usuário (nome, e-mail, senha) | `POST /auth/cadastro` |
| RF02 | Login por e-mail e senha, emitindo JWT | `POST /auth/login` |
| RF03 | Logout, bloqueando o uso do token depois de encerrada a sessão | `POST /auth/logout` |
| RF04 | Registro das medidas | `POST /me/medidas` |
| RF05 | Validação dos campos (obrigatoriedade, formato numérico, faixas) no backend | `POST /me/medidas` |
| RF06 | Visualização das medidas do usuário logado, com a data da última atualização | `GET /me/medidas` |
| RF07 | Exclusão das medidas | `DELETE /me/medidas` |
| RF08 | Geração do código de acesso único e aleatório, vinculado às medidas | `POST /me/medidas` |
| RF09 | Consulta do código de acesso do usuário logado (a cópia é feita pelo front) | `GET /me/codigo` |
| RF10 | API pública de consulta das medidas pelo código | `GET /medidas/{codigo}` |

Fora do escopo: excluir conta, gerar novo código, editar medidas, limite de requisições e LGPD/consentimento.

### 6.2 Requisitos não funcionais

| ID | Requisito | Como é atendido |
|---|---|---|
| RNF01 | Segurança | Senha com BCrypt; JWT com expiração de 60 min; `UseHttpsRedirection` e `UseHsts` (produção); consultas parametrizadas pelo EF Core; segredos fora do código (user-secrets / variáveis de ambiente); código de acesso gerado com `RandomNumberGenerator`. |
| RNF02 | Usabilidade e responsividade (apoio do backend) | Erros em português no padrão `ProblemDetails` (RFC 7807) com a lista de erros por campo; CORS configurável para o front React. |

### 6.3 Regras de negócio

- **RN01:** cada usuário possui um único conjunto de medidas. Um segundo `POST /me/medidas` retorna **409**.
- **RN02:** medidas em centímetros com 1 casa decimal; calçado na numeração brasileira, aceitando meio número (ex.: 37,5).
- **RN03:** faixas válidas — busto, tórax, cintura e quadril de 30 a 200; coxa de 20 a 100; calçado de 20 a 52 (múltiplo de 0,5).
- **RN04:** cada usuário possui um único código, gerado quando as medidas são salvas pela primeira vez. Ao excluir as medidas, o código é removido **na mesma transação** e a API pública passa a retornar 404 para ele.
- **RN05:** a exclusão das medidas é definitiva.
- **Código de acesso:** `MU-XXXX-XXXX` (14 caracteres), com 8 caracteres aleatórios de um alfabeto de 31 símbolos (A–Z sem I, L e O, mais os dígitos 2–9), ≈ 8,5 × 10¹¹ combinações. Em caso de colisão, gera outro (até 5 tentativas); a unicidade é garantida pelo índice `UNIQUE`.
- A API pública **nunca** expõe nome, e-mail ou ID do usuário.
- E-mail único e normalizado em minúsculas; senha de 8 a 72 caracteres.

### 6.4 Endpoints (prefixo `/api/v1`)

| Método e rota | Auth | Descrição | Respostas |
|---|---|---|---|
| `POST /auth/cadastro` | não | RF01 | 201, 400, 409 |
| `POST /auth/login` | não | RF02 — retorna `{ token, expiraEm }` | 200, 400, 401 |
| `POST /auth/logout` | sim | RF03 — invalida o token | 204, 401 |
| `POST /me/medidas` | sim | RF04, RF05, RF08 — salva e gera o código | 201, 400, 401, 409 |
| `GET /me/medidas` | sim | RF06 | 200, 401, 404 |
| `DELETE /me/medidas` | sim | RF07 — remove também o código | 204, 401, 404 |
| `GET /me/codigo` | sim | RF09 | 200, 401, 404 |
| `GET /medidas/{codigo}` | **não** | RF10 — pública | 200, 400, 404 |

**Cadastro** — `POST /api/v1/auth/cadastro`

```json
{ "nome": "Ana Beatriz dos Santos", "email": "ana@email.com", "senha": "senhaSegura123" }
```
Resposta `201`:
```json
{ "id": "0198...", "nome": "Ana Beatriz dos Santos", "email": "ana@email.com", "criadoEm": "2026-11-07T12:00:00+00:00" }
```

**Login** — `POST /api/v1/auth/login`

```json
{ "email": "ana@email.com", "senha": "senhaSegura123" }
```
Resposta `200`:
```json
{ "token": "eyJhbGciOi...", "expiraEm": "2026-11-07T13:00:00+00:00" }
```

**Salvar medidas e gerar o código** — `POST /api/v1/me/medidas` (header `Authorization: Bearer <token>`)

```json
{ "busto": 92.0, "torax": 88.0, "cintura": 74.0, "quadril": 100.5, "coxa": 58.0, "numeroCalcado": 37.5 }
```
Resposta `201`:
```json
{
  "medidas": {
    "busto": 92.0, "torax": 88.0, "cintura": 74.0, "quadril": 100.5, "coxa": 58.0, "numeroCalcado": 37.5,
    "unidade": "cm", "criadoEm": "2026-11-07T12:00:00+00:00", "atualizadoEm": "2026-11-07T12:00:00+00:00"
  },
  "codigo": "MU-7K3Q-9XPD"
}
```

**Minhas medidas** — `GET /api/v1/me/medidas` → `200` com o objeto `medidas` acima (`404` se ainda não houver medidas).

**Meu código** — `GET /api/v1/me/codigo`
```json
{ "codigo": "MU-7K3Q-9XPD", "criadoEm": "2026-11-07T12:00:00+00:00" }
```

**API pública (lojistas)** — `GET /api/v1/medidas/MU-7K3Q-9XPD` (sem autenticação). Resposta `200`:
```json
{
  "busto": 92.0, "torax": 88.0, "cintura": 74.0, "quadril": 100.5, "coxa": 58.0, "numeroCalcado": 37.5,
  "unidade": "cm", "atualizadoEm": "2026-11-07T12:00:00+00:00"
}
```
O código é aceito em maiúsculas ou minúsculas (a API normaliza). Formato inválido → `400`; código inexistente ou removido → `404`.

### 6.5 Códigos de status e formato de erro

| Status | Quando |
|---|---|
| 200 / 201 / 204 | Sucesso (consulta / criação / sem conteúdo) |
| 400 | Dados inválidos, JSON malformado ou código com formato inválido |
| 401 | Credenciais incorretas; token ausente, inválido, expirado ou encerrado |
| 404 | Medidas, código ou rota inexistente |
| 409 | E-mail já cadastrado; usuário que já possui medidas |
| 500 | Erro inesperado (detalhes apenas no log) |

Todos os erros seguem `ProblemDetails` (`application/problem+json`). Exemplo de validação (`400`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Dados inválidos",
  "status": 400,
  "detail": "Um ou mais campos são inválidos.",
  "instance": "/api/v1/me/medidas",
  "errors": {
    "cintura": [ "O campo cintura deve estar entre 30 e 200." ],
    "numeroCalcado": [ "O campo número do calçado deve ser múltiplo de 0,5 (ex.: 37 ou 37,5)." ]
  },
  "traceId": "00-..."
}
```

### 6.6 Modelo de dados (PostgreSQL)

```mermaid
erDiagram
    USUARIO ||--o| MEDIDA : possui
    USUARIO ||--o| CODIGO_ACESSO : possui

    USUARIO {
        uuid id PK
        varchar120 nome
        varchar160 email UK
        varchar100 senha_hash
        timestamptz criado_em
    }
    MEDIDA {
        uuid id PK
        uuid usuario_id FK,UK
        numeric41 busto
        numeric41 torax
        numeric41 cintura
        numeric41 quadril
        numeric41 coxa
        numeric31 numero_calcado
        timestamptz criado_em
        timestamptz atualizado_em
    }
    CODIGO_ACESSO {
        uuid id PK
        uuid usuario_id FK,UK
        varchar14 codigo UK
        timestamptz criado_em
    }
```

Tabelas e colunas em `snake_case`; `ON DELETE CASCADE` nas duas chaves estrangeiras; `CHECK` com as faixas da RN03 na tabela `medida`.

### 6.7 Arquitetura em camadas

```mermaid
flowchart LR
    C[Cliente: React / lojas] -->|HTTPS + JSON| CT[Controllers]
    CT --> S[Services]
    S --> R[Repositories]
    R --> DB[(PostgreSQL)]
```

```
src/MedidaUnica.Api/
├── Controllers/     # HTTP: rotas, status e contratos (Auth, Me, MedidasPublicas)
├── Services/        # regras de negócio (AuthService, MedidaService, gerador de código, JWT, denylist)
├── Repositories/    # acesso a dados via EF Core + unidade de trabalho (transação)
├── Domain/          # entidades (Usuario, Medida, CodigoAcesso)
├── Data/            # AppDbContext, mapeamentos (Fluent API) e migrations
├── Dtos/            # contratos de entrada e saída, separados das entidades
├── Auth/            # leitura das claims do token
├── Validation/      # validadores próprios (casas decimais, passo do calçado)
├── Errors/          # exceções de negócio e ProblemDetails
└── Configuration/   # JWT, Swagger, migrations no startup
```

### 6.8 Decisões técnicas

- **Logout com JWT sem estado:** cada token tem um `jti`. O logout coloca o `jti` em uma *denylist* em memória, com expiração igual à do token, consultada na validação (`OnTokenValidated`). **Limitação:** reiniciar a API limpa a lista (tokens encerrados voltam a valer até expirarem) e ela não é compartilhada entre instâncias. Em produção, usaria Redis ou uma tabela.
- **Código aleatório:** gerado com `RandomNumberGenerator.GetInt32` (sem viés), em um alfabeto sem caracteres ambíguos. Colisões são tratadas com checagem prévia e novas tentativas; a garantia final é o índice único.
- **Uma tabela para cada responsabilidade:** `usuario` (identidade), `medida` (dados corporais) e `codigo_acesso` (chave de compartilhamento). Assim a API pública consulta só o código e as medidas, sem tocar na tabela de usuários, e excluir as medidas remove o código sem afetar a conta.
- **Transações:** criar e excluir medidas + código usam um único `SaveChanges` (unidade de trabalho), portanto ou tudo acontece ou nada.
- **Validação:** `DataAnnotations` + validadores próprios (`CasasDecimais`, `MultiploDe`); as mensagens do .NET são substituídas por mensagens em português. Medidas com mais de 1 casa decimal são rejeitadas, em vez de arredondadas em silêncio.
- **Senha com máximo de 72 caracteres:** limite do BCrypt (acima disso os caracteres seriam ignorados).
- **Timing no login:** quando o e-mail não existe, ainda é feita uma verificação BCrypt fictícia, para a resposta não revelar se o e-mail está cadastrado.
- **Código em minúsculas:** a API pública aceita `mu-7k3q-9xpd` e normaliza para maiúsculas antes de validar o formato.
- **`TimeProvider`:** o relógio é injetado para facilitar testes futuros.
- **Testes de integração (planejado):** serão feitos com SQLite in-memory ou EF InMemory; a escolha será justificada aqui quando os testes forem criados.

## 7. Estratégia de branches

- `main`: versão estável, atualizada apenas por *merge* de uma `feature/*` revisada.
- `feature/fase-1`: desenvolvimento desta fase (a entrega é o último commit desta branch).
- Commits pequenos e descritivos, um por etapa (estrutura → modelo de dados → autenticação → medidas e código → API pública → documentação).

## 🤖 Desenvolvimento Assistido por IA

> **Transparência:** este projeto (**API**) foi desenvolvido com apoio intensivo de Inteligência Artificial, em conjunto com o repositório [`pucrs-disciplinaintegradora-medidaunica-web`](https://github.com/anabiax/pucrs-disciplinaintegradora-medidaunica-web). A IA atuou como parceira de desenvolvimento; **as decisões de produto, a revisão do código e a responsabilidade final são humanas**.

### Por que desenvolver com IA?

A IA já faz parte da rotina de quem trabalha com tecnologia. Mais do que "pedir código", o mercado vem consolidando um jeito de trabalhar em que o profissional **especifica, orquestra, revisa e valida**, enquanto a IA acelera a execução. Este projeto foi usado como laboratório para treinar essa prática de ponta a ponta, em um contexto acadêmico (PUCRS – Disciplina Integradora), mas seguindo abordagens que já são adotadas em times reais.

**Objetivos de aprendizagem:**

- Praticar **desenvolvimento orientado a especificação** (*spec-driven development*): descrever telas, fluxos e comportamentos antes de gerar código.
- Treinar **engenharia de contexto e de prompts**: dar à IA o contexto certo, incluindo o contrato da API e as convenções do front-end.
- Usar **skills e instruções reutilizáveis** para padronizar componentes, estilo e boas práticas.
- Medir **velocidade de entrega** sem abrir mão de qualidade, mantendo o humano no controle (*human-in-the-loop*).
- Desenvolver **senso crítico** para revisar, testar e corrigir o que a IA produz.

### Como a IA foi usada (fluxo de trabalho)

```
Especificação  →  Plano  →  Implementação  →  Revisão  →  Testes  →  Documentação
   (humano)      (humano    (IA, com         (humano +    (IA gera,   (IA rascunha,
                  + IA)      contexto)         IA)        humano valida) humano aprova)
```

1. **Especificação:** telas, fluxos de usuário, estados (carregando, vazio, erro) e critérios de aceite descritos antes da codificação.
2. **Integração com a API:** o contrato do repositório da API serve de referência para a IA gerar o consumo dos endpoints de forma consistente.
3. **Implementação:** a IA gera componentes e páginas tarefa a tarefa, seguindo padrões de código e de interface definidos pelo projeto.
4. **Revisão:** todo trecho gerado é lido, questionado e, quando necessário, refeito. Nada entra sem entendimento.
5. **Testes e usabilidade:** validação dos fluxos principais, responsividade e acessibilidade com apoio da IA para gerar cenários.
6. **Documentação:** README e instruções de execução são rascunhados pela IA e revisados por humanos.

### Conceitos de IA colocados em prática

| Conceito | O que significa | Como foi aplicado neste projeto |
|---|---|---|
| **Especificação (spec-driven)** | A especificação é a fonte da verdade; o código é consequência | Descrição de telas, fluxos e critérios de aceite antes de gerar a interface |
| **Engenharia de contexto** | Entregar à IA somente o contexto relevante, bem estruturado | Contrato da API, estrutura de pastas e convenções do front-end compartilhados com a IA |
| **Human-in-the-loop** | O humano aprova, corrige e decide nos pontos críticos | Revisão de cada entrega; decisões de UX e de arquitetura tomadas por pessoas |
| **Verificação** | Confiança vem de evidência, não da aparência do código | Execução da aplicação, testes dos fluxos e checagem de acessibilidade e responsividade |
| **Iteração curta** | Ciclos pequenos reduzem erro e retrabalho | Tarefas pequenas, commits frequentes, ajuste de prompt a cada rodada |
| **Rastreabilidade** | Poder mostrar o que foi feito e como |

### Ferramentas utilizadas

- **Assistente(s) de IA:** `[Claude Code, Gemini, Copilot]`
- **Ambiente de desenvolvimento:** `[VS Code, Visual Studio, terminal]`

### Responsabilidade e boas práticas

- Todo código gerado foi **lido, entendido e validado** por quem assina o projeto.
- **Dados sensíveis, credenciais e chaves** não são compartilhados com ferramentas de IA nem versionados no repositório.
- Interface revisada quanto a **acessibilidade, responsividade e tratamento de erros**.
- A IA pode errar ou "alucinar": por isso a ênfase em especificação, testes e revisão.

### Aprendizados

- **O que funcionou bem:** `[Geração de código. Com a especificação clara e o contexto certo, a IA produziu endpoints, regras e estruturas rapidamente, o que liberou tempo para revisar e decidir.]`
- **Onde a IA errou ou precisou de correção:** `[o fluxo de navegação entre as telas, no repositório Web, foi corrigido algumas vezes. Isso reforçou que fluxos que cruzam partes do sistema precisam estar bem descritos na especificação, inclusive no que a API precisa entregar para sustentá-los.]`
- **O que faria diferente:** `[descrever os fluxos de ponta a ponta na especificação desde o início, alinhando contrato da API e telas, e validar a integração logo nas primeiras entregas. Também transformar as correções recorrentes em instruções ou skills reutilizáveis para a IA não repetir os mesmos erros.]`
- **Principal lição:** a qualidade do resultado depende mais da clareza da especificação e da disciplina de revisão do que do modelo usado.