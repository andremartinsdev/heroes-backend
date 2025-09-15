# Heroes API

Uma API REST completa para gerenciar heróis e seus superpoderes, desenvolvida em ASP.NET Core com Entity Framework Core e PostgreSQL.

## 📋 Índice

- [Pré-requisitos](#pré-requisitos)
- [Configuração do Banco de Dados](#configuração-do-banco-de-dados)
- [Instalação e Execução](#instalação-e-execução)
- [Entity Framework Migrations](#entity-framework-migrations)
- [Documentação da API](#documentação-da-api)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Exemplos de Uso](#exemplos-de-uso)
- [Solução de Problemas](#solução-de-problemas)

## 🔧 Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) (versão 12 ou superior)
- [Git](https://git-scm.com/downloads)
- [Entity Framework Core Tools](https://docs.microsoft.com/en-us/ef/core/cli/dotnet) (para migrations)

### Instalar EF Core Tools
```bash
dotnet tool install --global dotnet-ef
```

## 🗄️ Configuração do Banco de Dados

### 1. Instalar PostgreSQL

**Ubuntu/Debian:**
```bash
sudo apt update
sudo apt install postgresql postgresql-contrib
```

**Windows:**
Baixe e instale o PostgreSQL do [site oficial](https://www.postgresql.org/download/windows/).

**macOS:**
```bash
brew install postgresql
```

### 2. Criar o Banco de Dados

Execute os seguintes comandos SQL no PostgreSQL:

```sql
-- Conectar como superusuário
sudo -u postgres psql

-- Criar usuário
CREATE USER andre WITH PASSWORD '1234';

-- Criar banco de dados
CREATE DATABASE heroes OWNER andre;

-- Conceder privilégios
GRANT ALL PRIVILEGES ON DATABASE heroes TO andre;

-- Conectar ao banco heroes
\c heroes

-- Criar tabelas
CREATE TABLE heroes (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    description TEXT NOT NULL,
    date_of_birth DATE,
    height INTEGER NOT NULL,
    weight INTEGER NOT NULL
);

CREATE TABLE power (
    id SERIAL PRIMARY KEY,
    superpower VARCHAR(50) NOT NULL,
    description VARCHAR(250)
);

CREATE TABLE hero_power (
    hero_id INTEGER NOT NULL,
    power_id INTEGER NOT NULL,
    PRIMARY KEY (hero_id, power_id),
    FOREIGN KEY (hero_id) REFERENCES heroes(id) ON DELETE CASCADE,
    FOREIGN KEY (power_id) REFERENCES power(id) ON DELETE CASCADE
);

-- Inserir dados iniciais dos poderes
INSERT INTO power (id, superpower, description) VALUES
(1, 'Super Força', 'Capacidade de levantar objetos extremamente pesados.'),
(2, 'Voo', 'Capacidade de voar em altas velocidades.'),
(3, 'Invisibilidade', 'Pode ficar invisível à vontade.'),
(4, 'Telepatia', 'Capacidade de ler e comunicar-se com a mente.'),
(5, 'Telecinese', 'Mover objetos com o poder da mente.'),
(6, 'Velocidade Sobrehumana', 'Capacidade de se mover em velocidades incríveis.'),
(7, 'Regeneração', 'Capacidade de curar ferimentos rapidamente.'),
(8, 'Controle do Fogo', 'Manipular e gerar fogo com as mãos.'),
(9, 'Controle da Água', 'Manipular a água e criar formas com ela.'),
(10, 'Campo de Força', 'Criar barreiras protetoras invisíveis.');

-- Conceder privilégios nas tabelas
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO andre;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO andre;

-- Sair do psql
\q
```

### 3. Verificar Conexão

Teste a conexão com o banco:
```bash
psql -h localhost -p 5432 -U andre -d heroes
```

## 🚀 Instalação e Execução

### 1. Clonar o Repositório
```bash
git clone <url-do-repositorio>
cd heroes-api
```

### 2. Navegar para a Pasta do Projeto
```bash
cd Heroes
```

### 3. Restaurar Dependências
```bash
dotnet restore
```

### 4. Configurar a Porta (Opcional)

Para rodar na porta 5000, edite o arquivo `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:5000"
    },
    "https": {
      "applicationUrl": "https://localhost:5001;http://localhost:5000"
    }
  }
}
```

### 5. Aplicar Migrations (Se necessário)
```bash
dotnet ef database update
```

### 6. Executar a API
```bash
dotnet run
```

A API estará disponível em:
- **HTTP**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`

## 🏗️ Entity Framework Migrations

### O que são Migrations?

As **Migrations** são uma funcionalidade do Entity Framework Core que permite versionar e evoluir o esquema do banco de dados de forma controlada. Elas funcionam como um sistema de controle de versão para a estrutura do banco.

### Migrations Existentes no Projeto

```
Heroes/Database/Migrations/
├── 20250914191346_Initial.cs                    # Migration inicial
├── 20250914191346_Initial.Designer.cs           # Metadados da migration inicial
├── 20250915042240_RenameHeroeIdToHeroId.cs      # Correção de nomenclatura
├── 20250915042240_RenameHeroeIdToHeroId.Designer.cs # Metadados da correção
└── HeroesDbContextModelSnapshot.cs              # Snapshot atual do modelo
```

#### 1. Migration Inicial (20250914191346_Initial)
- Criou as tabelas `heroes`, `power` e `hero_power`
- Inseriu 10 poderes pré-definidos
- Configurou relacionamentos many-to-many

#### 2. Migration de Correção (20250915042240_RenameHeroeIdToHeroId)
- Corrigiu erro de nomenclatura: `heroe_id` → `hero_id`

### Comandos de Migration

#### Criar Nova Migration
```bash
dotnet ef migrations add NomeDaMigration
```

#### Aplicar Migrations
```bash
dotnet ef database update
```

#### Aplicar Migration Específica
```bash
dotnet ef database update NomeDaMigration
```

#### Remover Última Migration (não aplicada)
```bash
dotnet ef migrations remove
```

#### Listar Migrations
```bash
dotnet ef migrations list
```

#### Gerar Script SQL
```bash
dotnet ef migrations script
```

### Exemplo: Adicionar Nova Coluna

**1. Modificar o Modelo:**
```csharp
// Domain/HeroDomain.cs
public class HeroDomain
{
    // ... propriedades existentes
    public string? Alias { get; set; } // Nova propriedade
}
```

**2. Criar e Aplicar Migration:**
```bash
dotnet ef migrations add AddHeroAlias
dotnet ef database update
```

##  Documentação da API

### Base URL
```
http://localhost:5000
```

### Endpoints

#### 🦸 Heróis

##### Criar Herói
```http
POST /hero
Content-Type: application/json

{
  "name": "Superman",
  "description": "O Homem de Aço",
  "height": 191,
  "weight": 101,
  "dateOfBirth": "1938-04-18"
}
```

**Resposta:** `201 Created`

##### Listar Todos os Heróis
```http
GET /hero
```

**Resposta:**
```json
[
  {
    "id": 1,
    "name": "Superman",
    "description": "O Homem de Aço",
    "dateOfBirth": "1938-04-18T00:00:00",
    "height": 191,
    "weight": 101
  }
]
```

##### Buscar Herói por ID
```http
GET /hero/{id}
```

**Resposta:**
```json
{
  "id": 1,
  "name": "Superman",
  "description": "O Homem de Aço",
  "dateOfBirth": "1938-04-18T00:00:00",
  "height": 191,
  "weight": 101
}
```

**Erro:** `404 Not Found` se herói não existir

##### Atualizar Herói
```http
PUT /hero/{id}
Content-Type: application/json

{
  "name": "Superman Atualizado",
  "description": "O Homem de Aço mais poderoso",
  "height": 191,
  "weight": 101,
  "dateOfBirth": "1938-04-18"
}
```

**Resposta:** `204 No Content`

**Erro:** `404 Not Found` se herói não existir

##### Deletar Herói
```http
DELETE /hero?id={id}
```

**Resposta:** `200 OK`

#### ⚡ Poderes dos Heróis

##### Adicionar Poder ao Herói
```http
POST /hero-powers
Content-Type: application/json

{
  "heroId": 1,
  "powerId": 1
}
```

**Resposta:** `200 OK`

##### Listar Poderes do Herói
```http
GET /hero-powers/{heroId}
```

**Resposta:**
```json
[
  {
    "heroName": "Superman",
    "powerId": 1,
    "powerName": "Super Força"
  },
  {
    "heroName": "Superman",
    "powerId": 2,
    "powerName": "Voo"
  }
]
```

##### Remover Poder do Herói
```http
DELETE /hero-powers/{heroId}/{powerId}
```

**Resposta:** `204 No Content`

## 🏗️ Estrutura do Projeto

```
Heroes/
├── Controllers/           # Controladores da API
│   ├── HeroesController.cs
│   └── HeroPowerController.cs
├── Database/             # Configuração do banco
│   ├── HeroesDbContext.cs
│   └── Migrations/       # Migrations do EF Core
├── Dtos/                 # Data Transfer Objects
│   ├── CreateHeroDto.cs
│   ├── GetHeroDto.cs
│   ├── UpdateHeroDto.cs
│   ├── CreateHeroPowerDto.cs
│   └── HeroPowerDto.cs
├── Repository/           # Camada de acesso a dados
│   ├── Interfaces/
│   ├── HeroPowerRepository.cs
│   └── HeroesRepository.cs
├── Services/             # Lógica de negócio
│   ├── Interfaces/
│   ├── HeroPowerService.cs
│   ├── CreateHeroeService.cs
│   ├── GetHeroesService.cs
│   ├── GetHeroeByIdService.cs
│   ├── UpdateHeroeService.cs
│   └── DeleteHeroService.cs
├── Properties/
│   └── launchSettings.json
├── Program.cs            # Ponto de entrada
└── appsettings.json      # Configurações
```

## 💡 Exemplos de Uso

### 1. Criar um Herói
```bash
curl -X POST "http://localhost:5000/hero" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Batman",
    "description": "O Cavaleiro das Trevas",
    "height": 188,
    "weight": 95,
    "dateOfBirth": "1939-05-01"
  }'
```

### 2. Listar Todos os Heróis
```bash
curl -X GET "http://localhost:5000/hero"
```

### 3. Buscar Herói por ID
```bash
curl -X GET "http://localhost:5000/hero/1"
```

### 4. Atualizar Herói
```bash
curl -X PUT "http://localhost:5000/hero/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Batman Atualizado",
    "description": "O Cavaleiro das Trevas mais sombrio",
    "height": 188,
    "weight": 95,
    "dateOfBirth": "1939-05-01"
  }'
```

### 5. Adicionar Poder ao Herói
```bash
curl -X POST "http://localhost:5000/hero-powers" \
  -H "Content-Type: application/json" \
  -d '{
    "heroId": 1,
    "powerId": 3
  }'
```

### 6. Listar Poderes do Herói
```bash
curl -X GET "http://localhost:5000/hero-powers/1"
```

### 7. Remover Poder do Herói
```bash
curl -X DELETE "http://localhost:5000/hero-powers/1/3"
```

### 8. Deletar Herói
```bash
curl -X DELETE "http://localhost:5000/hero?id=1"
```

### 9. Usando o Swagger UI

1. Acesse `http://localhost:5000/swagger`
2. Explore os endpoints disponíveis
3. Teste as operações diretamente na interface

## 🔧 Configurações Adicionais

### Variáveis de Ambiente

Você pode configurar a connection string através de variáveis de ambiente:

```bash
export ConnectionStrings__Postgresql="Host=localhost;Port=5432;Database=heroes;Username=andre;Password=1234"
```

### Logs

Os logs são configurados no `appsettings.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### CORS

A API está configurada para aceitar requisições de `http://localhost:5173` (frontend React/Vue).

## 🐛 Solução de Problemas

### Erro de Conexão com o Banco
- Verifique se o PostgreSQL está rodando: `sudo systemctl status postgresql`
- Confirme as credenciais no `appsettings.json`
- Teste a conexão manualmente com `psql -h localhost -U andre -d heroes`

### Porta em Uso
- Altere a porta no `launchSettings.json`
- Ou mate o processo que está usando a porta:
```bash
sudo lsof -ti:5000 | xargs kill -9
```

### Dependências
- Execute `dotnet restore` para restaurar pacotes
- Verifique se o .NET 8.0 está instalado: `dotnet --version`
- Instale o EF Core Tools: `dotnet tool install --global dotnet-ef`

### Erro de Migration
- Verifique se o banco existe: `dotnet ef database create`
- Aplique as migrations: `dotnet ef database update`
- Se houver conflitos, remova a migration problemática: `dotnet ef migrations remove`

### Erro: "The value of 'HeroPowerDomain.HeroId' is unknown"
Este erro ocorre quando há inconsistência na configuração de injeção de dependência. Verifique se:
- O `Program.cs` está registrando as implementações corretas
- O `DbContext` está configurado
- As interfaces estão alinhadas com as implementações

## 📊 Monitoramento

### Verificar Migrations Aplicadas
```sql
-- No PostgreSQL
SELECT * FROM __EFMigrationsHistory ORDER BY MigrationId;
```

### Verificar Estrutura Atual
```sql
-- Listar tabelas
\dt

-- Descrever tabela específica
\d heroes
\d hero_power
\d power
```

##  Funcionalidades Implementadas

- ✅ CRUD completo de Heróis
- ✅ Gerenciamento de Poderes (relacionamento many-to-many)
- ✅ Entity Framework Core com PostgreSQL
- ✅ Migrations para versionamento do banco
- ✅ Swagger UI para documentação interativa
- ✅ CORS configurado
- ✅ Arquitetura em camadas (Controller → Service → Repository)
- ✅ DTOs para transferência de dados
- ✅ Tratamento de erros
- ✅ Dados iniciais pré-carregados

## 🤝 Contribuição

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📝 Notas Importantes

- A API usa Entity Framework Core com PostgreSQL
- Todas as operações são assíncronas
- O relacionamento entre heróis e poderes é many-to-many
- Os dados dos poderes são pré-carregados no banco
- A API inclui CORS configurado para `http://localhost:5173`
- As migrations garantem evolução controlada do banco de dados
- A arquitetura segue os princípios SOLID e Clean Architecture
```

Esta documentação completa inclui:

1. **Instruções de instalação** passo a passo
2. **Configuração do banco de dados** com SQL completo
3. **Documentação completa das migrations** do Entity Framework
4. **API endpoints** com exemplos dea requisições e respostas
5. **Estrutura do projeto** detalhada
6. **Exemplos práticos** com curl
7. **Solução de problemas** comuns
8. **Comandos de migration** e gerenciamento do banco
9. **Configurações adicionais** e monitoramento

A documentação está pronta para uso e cobre todos os aspectos necessários para rodar e entender o projeto Heroes API! 