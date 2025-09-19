# CondominioHyrule

Sistema de controle de medição de consumo em condomínio, desenvolvido em **.NET 8.0** com **Entity Framework Core**, **PostgreSQL**, e arquitetura modular (API, Application, Domain, Infrastructure, CrossCutting e UtilLibrary).

Sistema de Controle do condomínio, mais especificamente focado no consumo de gás (outras funcionalidades podem ser adicionadas ao sistema, considerando sua escalabilidade proporcionada pelo padrão CQRS)

---

## Estrutura do Projeto

O projeto está organizado da seguinte forma:

CondominioHyrule.sln
│
├── CondominioHyrule.API/ # Projeto principal da API (Web API)
├── CondominioHyrule.Application/ # Lógica de aplicação e serviços
├── CondominioHyrule.Domain/ # Entidades e modelos de domínio
├── CondominioHyrule.Infrastructure/ # Acesso a dados, repositórios, EF Core
├── CondominioHyrule.CrossCutting/ # Configurações e dependências cruzadas
├── CondominioHyrule.UtilLibrary/ # Helpers e utilitários (ex.: PasswordHelper)
├── setup.ps1 # Script para criar o banco e executar migrations
└── .env # Arquivo de variáveis de ambiente (não versionado)


### Detalhes dos projetos

- **API**: Controladores, rotas e autenticação JWT.
- **Application**: Serviços de aplicação, regras de negócio e consultas.
- **Domain**: Entidades principais, enums e modelos do sistema.
- **Infrastructure**: Contexto EF Core, repositórios e configuração de banco.
- **CrossCutting**: Injeção de dependências e serviços transversais.
- **UtilLibrary**: Helpers e funções auxiliares, como hashing de senhas.

---

## Requisitos

- .NET 8.0 SDK
- PostgreSQL
- PowerShell (para execução do `setup.ps1`)
- Visual Studio 2022 ou VS Code (opcional)

---

## Instalação

1. **Clone o repositório:**

```bash
git clone https://github.com/lleemmooss/CondominioHyrule.git
cd CondominioHyrule

2. Crie o arquivo .env na raiz do projeto (mesmo nível do .sln) com as seguintes variáveis: 

DB_HOST=localhost
DB_PORT= [suaporta]
DB_NAME=CondominioDB
DB_USER=postgres
DB_PASSWORD=[suasenha]
JWT_SECRET=[sua_chave_secreta]

3. Execute o script de setup no PowerShell. Abra-o como admnistrador. (criação do banco e aplicação das migrations):

.\setup.ps1

Isso criará o banco CondominioDB no PostgreSQL e aplicará todas as migrations.

====> ATENÇÃO **Preencha as várias do setup.ps1 com as informações de seu ambiente (HOST, SENHA, USER e PASSWORD)!!!!

param(
    [string]$dbName = "CondominioDB",
    [string]$dbUser = "postgres",
    [string]$dbPassword = "[SUASENHA]",
    [string]$dbHost = "localhost",
    [int]$dbPort = 5432
)

4. Rodar a API (abrir o projeto no Visual Studio 2022):

A API estará disponível ena porta configurada no launchSettings.json (O VS2022 abre automaticamente o Swagger).

Swagger / Testes:

Insira o token JWT no Swagger usando o botão Authorize, se necessário.

Estrutura de Autenticação

LoginController gera tokens JWT ao autenticar usuários.

Roles:

Admin: acesso total a todas as rotas.

Commum: acesso apenas a rotas de Medição e de consultas.

Senhas são armazenadas de forma segura utilizando BCrypt via PasswordHelper.

IMPORTANTE: o processo de Migrations cria automaticamente o seguinte usuário na tabela "funcionários":

username: administrador
password: SenhaForte1234!

É necessário autenticar no sistema para o acesso das rotas! 

Observações

Variáveis sensíveis estão no .env e não devem ser commitadas.

Todas as migrations e repositórios estão configurados para rodar de forma relativa à raiz da solução.

O script setup.ps1 deve ser executado sempre que o banco não existir ou for necessário recriá-lo.

Modelo para o ".env":

# Database
DB_HOST=
DB_PORT=
DB_NAME=
DB_USER=
DB_PASSWORD=

# JWT
JWT_SECRET=