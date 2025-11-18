# OdontoAnamnese Digital API

## Descrição do Projeto

A **OdontoAnamnese Digital API** é uma aplicação RESTful desenvolvida em **C# com .NET 8.0** que implementa um **CRUD completo** para o gerenciamento de anamneses digitais no sistema **OdontoAnamnese Digital**. Este projeto foi desenvolvido como parte da disciplina de **Engenharia de Software** e **Elicitação de Requisitos** da Universidade Positivo.

### Objetivo

A API resolve o problema central do projeto: **eliminar formulários físicos e agilizar o atendimento odontológico** através de um sistema digital de preenchimento de anamneses. A entidade principal da API é a **Anamnese**, que armazena todas as informações de saúde do paciente de forma segura e estruturada.

### Funcionalidades Principais

A API implementa um **CRUD completo** (Create, Read, Update, Delete) para a entidade Anamnese, com as seguintes operações:

*   **GET /api/anamnesas** – Listar todas as anamneses cadastradas.
*   **GET /api/anamnesas/{id}** – Obter uma anamnese específica pelo ID.
*   **POST /api/anamnesas** – Criar uma nova anamnese.
*   **PUT /api/anamnesas/{id}** – Atualizar uma anamnese existente.
*   **DELETE /api/anamnesas/{id}** – Deletar uma anamnese.
*   **GET /api/anamnesas/status/{status}** – Filtrar anamneses por status (Pendente, Aprovada, Rejeitada).
*   **GET /api/anamnesas/paciente/{pacienteId}** – Obter o histórico de anamneses de um paciente.

### Requisitos Atendidos

A API atende aos seguintes requisitos do projeto OdontoAnamnese Digital:

*   **RF001:** Permitir que o paciente realize o preenchimento digital da anamnese antes da consulta.
*   **RF002:** Armazenar respostas do paciente em banco de dados centralizado e seguro.
*   **RF003:** Permitir ao dentista acessar o histórico completo de anamnese de um paciente.
*   **RF004:** Gerar alertas automáticos para condições críticas (alergias, doenças).
*   **RF005:** Permitir que o professor revise e aprove/reprove as anamneses dos alunos.

### Tecnologias Utilizadas

*   **Linguagem:** C# (.NET 8.0)
*   **Framework:** ASP.NET Core Web API
*   **Banco de Dados:** SQL Server (LocalDB)
*   **ORM:** Entity Framework Core 8.0
*   **Documentação:** Swagger/OpenAPI
*   **Controle de Versão:** Git/GitHub

### Estrutura do Projeto

```
OdontoAnamnese_API/
├── Models/
│   └── Anamnese.cs                 # Entidade Anamnese
├── Data/
│   └── AnamneseContext.cs          # DbContext do Entity Framework
├── Controllers/
│   └── AnamnesasController.cs      # Controller com CRUD completo
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs
│   └── AnamneseContextModelSnapshot.cs
├── Program.cs                       # Configuração da aplicação
├── appsettings.json                 # Configurações gerais
├── appsettings.Development.json     # Configurações de desenvolvimento
├── OdontoAnamnese_API.csproj        # Arquivo de projeto
├── .gitignore                       # Arquivo de exclusão Git
└── README.md                        # Este arquivo
```

### Como Executar o Projeto

#### Pré-requisitos

*   .NET 8.0 SDK instalado
*   SQL Server (LocalDB) ou SQL Server Express
*   Visual Studio 2022 ou Visual Studio Code

#### Passos

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/seu-usuario/OdontoAnamnese_API.git
    cd OdontoAnamnese_API
    ```

2.  **Restaure as dependências:**
    ```bash
    dotnet restore
    ```

3.  **Aplique as migrations (cria o banco de dados):**
    ```bash
    dotnet ef database update
    ```

4.  **Execute a aplicação:**
    ```bash
    dotnet run
    ```

5.  **Acesse a API:**
    *   A API estará disponível em: `https://localhost:5001`
    *   Swagger UI (documentação interativa): `https://localhost:5001/swagger`

### Exemplos de Uso

#### 1. Listar todas as anamneses
```bash
GET https://localhost:5001/api/anamnesas
```

#### 2. Obter uma anamnese específica
```bash
GET https://localhost:5001/api/anamnesas/1
```

#### 3. Criar uma nova anamnese
```bash
POST https://localhost:5001/api/anamnesas
Content-Type: application/json

{
  "pacienteId": 1,
  "nomeCompleto": "João Silva",
  "dataNascimento": "1990-05-15",
  "genero": "Masculino",
  "endereco": "Rua das Flores, 123",
  "telefone": "(41) 99999-9999",
  "email": "joao@example.com",
  "doencasCronicas": "Diabetes",
  "alergias": "Penicilina",
  "medicamentos": "Metformina",
  "fumante": false,
  "consumeAlcool": false,
  "alunoResponsavelId": 1
}
```

#### 4. Atualizar uma anamnese
```bash
PUT https://localhost:5001/api/anamnesas/1
Content-Type: application/json

{
  "nomeCompleto": "João Silva",
  "status": "Aprovada",
  "dentistaAprovadorId": 1,
  "observacoes": "Anamnese aprovada pelo professor"
}
```

#### 5. Deletar uma anamnese
```bash
DELETE https://localhost:5001/api/anamnesas/1
```

#### 6. Filtrar anamneses por status
```bash
GET https://localhost:5001/api/anamnesas/status/Pendente
```

#### 7. Obter histórico de anamneses de um paciente
```bash
GET https://localhost:5001/api/anamnesas/paciente/1
```

### Documentação da API

A API possui documentação completa e interativa via **Swagger/OpenAPI**. Após executar o projeto, acesse:

```
https://localhost:5001/swagger
```

### Banco de Dados

#### Tabela: Anamneses

| Coluna | Tipo | Descrição |
| :--- | :--- | :--- |
| Id | int | Identificador único (PK) |
| PacienteId | int | ID do paciente |
| NomeCompleto | nvarchar(150) | Nome completo do paciente |
| DataNascimento | datetime2 | Data de nascimento |
| Genero | nvarchar(50) | Gênero (Masculino, Feminino, Outro) |
| Endereco | nvarchar(300) | Endereço completo |
| Telefone | nvarchar(20) | Telefone de contato |
| Email | nvarchar(100) | E-mail |
| ContatoEmergencia | nvarchar(max) | Contato de emergência |
| DoencasCronicas | nvarchar(max) | Doenças crônicas |
| Alergias | nvarchar(max) | Alergias |
| Medicamentos | nvarchar(max) | Medicamentos em uso |
| CirugiasAnteriores | nvarchar(max) | Cirurgias anteriores |
| Fumante | bit | Se é fumante |
| ConsomeAlcool | bit | Se consome álcool |
| NivelAtividadeFisica | nvarchar(max) | Nível de atividade física |
| HistoricoOdontologico | nvarchar(max) | Histórico odontológico |
| TemMedoOdontologico | bit | Se tem medo odontológico |
| DescricaoMedoOdontologico | nvarchar(max) | Descrição do medo |
| DataPreenchimento | datetime2 | Data de preenchimento |
| DataAprovacao | datetime2 | Data de aprovação |
| DentistaAprovadorId | int | ID do dentista aprovador |
| Status | nvarchar(20) | Status (Pendente, Aprovada, Rejeitada) |
| Observacoes | nvarchar(max) | Observações |
| AlunoResponsavelId | int | ID do aluno responsável |
| DataCriacao | datetime2 | Data de criação |
| DataUltimaAtualizacao | datetime2 | Data da última atualização |

### Tratamento de Erros

A API implementa tratamento robusto de erros com mensagens descritivas:

*   **400 Bad Request:** Dados inválidos ou incompletos.
*   **404 Not Found:** Recurso não encontrado.
*   **500 Internal Server Error:** Erro no servidor.

### Logging

A API implementa logging completo usando o `ILogger` do .NET, registrando:

*   Operações CRUD (criação, leitura, atualização, deleção).
*   Erros e exceções.
*   Informações de rastreamento.

### Segurança

*   **Validação de Entrada:** Todos os dados são validados antes de serem armazenados.
*   **Índices no Banco:** Índices criados para melhor performance e segurança.
*   **CORS:** Configurado para aceitar requisições de qualquer origem (configurável).

### Próximas Melhorias

*   Implementar autenticação JWT.
*   Adicionar relacionamentos com entidades Paciente e Dentista.
*   Implementar paginação e filtros avançados.
*   Adicionar testes unitários e de integração.
*   Implementar criptografia de dados sensíveis.

### Autores

*   **Equipe OdontoAnamnese Digital**
*   Universidade Positivo
*   Disciplina: Engenharia de Software e Elicitação de Requisitos

### Licença

Este projeto é fornecido como parte da disciplina e não possui licença comercial.

### Contato

Para dúvidas ou sugestões, entre em contato com a equipe de desenvolvimento.

---

**Versão:** 1.0  
**Data:** Novembro de 2025  
**Status:** Desenvolvimento
