# Teste técnico HMZ: front-end e back-end

Painel em que o administrador faz login e gerencia usuários: lista, edita, exclui e, como extra, cria.

- API: ASP.NET Core (.NET 10), Entity Framework Core e PostgreSQL
- Front: Blazor WebAssembly com MudBlazor

## Pré-requisitos

- .NET 10 SDK
- Docker (ou PostgreSQL instalado na máquina)

## Como rodar

1. Suba o banco, na raiz do projeto:

       docker compose up -d

2. Em um terminal, inicie a API (http://localhost:5080):

       dotnet run --project src/Hmz.Api

3. Em outro terminal, inicie o front (http://localhost:5090):

       dotnet run --project src/Hmz.Web

4. Acesse http://localhost:5090 e entre com:

       E-mail: admin@hmz.com
       Senha:  Admin@123

## Banco de dados

O script `database/schema.sql` cria a tabela. O Docker o executa na primeira subida.

Sem Docker, crie o banco e rode o script:

    psql -U postgres -c "CREATE DATABASE hmz"
    psql -U postgres -d hmz -f database/schema.sql

O Docker usa a porta 5433 para não conflitar com um PostgreSQL já instalado. Sem Docker, troque para 5432 (e ajuste usuário e senha, se preciso) em `src/Hmz.Api/appsettings.Development.json`.

Na primeira execução a API cadastra o administrador e 12 usuários de exemplo.

## Rotas

| Método | Rota | Uso |
|---|---|---|
| POST | /api/login | Autentica e devolve o token |
| GET | /api/users?page=1&per_page=5 | Lista paginada |
| GET | /api/users/{id} | Busca por id |
| PUT | /api/users/{id} | Atualiza |
| DELETE | /api/users/{id} | Exclui |
| POST | /api/users | Cria (rota extra, para o botão "Novo") |

As rotas de usuários exigem o header `Authorization: Bearer <token>`.

## Decisões que tomei

- Fiz o front consumir a API deste repositório, que segue o formato da reqres.in.
- Só administradores fazem login.
- As senhas são gravadas com hash.
- O administrador não consegue excluir a própria conta.
- Mantive "Esqueci minha senha" e "Cadastre-se" como no protótipo, mas sem funcionalidade, porque estão fora do escopo do teste.
- A chave JWT e a senha do banco estão no repositório só para rodar localmente. Em produção elas ficariam em variáveis de ambiente.
