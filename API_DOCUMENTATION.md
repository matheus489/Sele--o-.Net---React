# Documentação da API - Person Registration System

## 📋 Visão Geral

A API Person Registration System é uma API REST desenvolvida em .NET 8 que permite o cadastro, consulta, atualização e exclusão de pessoas. A API possui versionamento (v1 e v2) e autenticação JWT.

**Base URL**: `https://localhost:5001`

## 🔐 Autenticação

A API utiliza JWT (JSON Web Token) para autenticação. Todos os endpoints (exceto login) requerem o header de autorização:

```
Authorization: Bearer {token}
```

### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

**Resposta de Sucesso (200)**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-02T12:00:00Z",
  "username": "admin"
}
```

**Resposta de Erro (401)**:
```json
{
  "message": "Credenciais inválidas"
}
```

## 📊 Modelos de Dados

### Person (Pessoa)
```json
{
  "id": 1,
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735",
  "dataCadastro": "2024-01-01T10:00:00Z",
  "dataAtualizacao": "2024-01-01T10:00:00Z",
  "endereco": "Rua das Flores, 123"
}
```

### PersonCreate (Criação de Pessoa)
```json
{
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735"
}
```

### PersonV2Create (Criação de Pessoa v2)
```json
{
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735",
  "endereco": "Rua das Flores, 123"
}
```

## 🔄 Endpoints da API

### API v1 - Pessoas (Endereço Opcional)

#### Listar Todas as Pessoas
```http
GET /api/v1/persons
Authorization: Bearer {token}
```

**Resposta (200)**:
```json
[
  {
    "id": 1,
    "nome": "João Silva",
    "sexo": "Masculino",
    "email": "joao@email.com",
    "dataNascimento": "1990-01-01T00:00:00Z",
    "naturalidade": "São Paulo",
    "nacionalidade": "Brasileiro",
    "cpf": "11144477735",
    "dataCadastro": "2024-01-01T10:00:00Z",
    "dataAtualizacao": "2024-01-01T10:00:00Z",
    "endereco": null
  }
]
```

#### Buscar Pessoa por ID
```http
GET /api/v1/persons/{id}
Authorization: Bearer {token}
```

**Resposta (200)**:
```json
{
  "id": 1,
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735",
  "dataCadastro": "2024-01-01T10:00:00Z",
  "dataAtualizacao": "2024-01-01T10:00:00Z",
  "endereco": null
}
```

**Resposta (404)**:
```json
{
  "message": "Pessoa não encontrada"
}
```

#### Buscar Pessoa por CPF
```http
GET /api/v1/persons/cpf/{cpf}
Authorization: Bearer {token}
```

**Resposta (200)**: Mesmo formato da busca por ID
**Resposta (404)**: Mesmo formato da busca por ID

#### Criar Nova Pessoa
```http
POST /api/v1/persons
Authorization: Bearer {token}
Content-Type: application/json

{
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735"
}
```

**Resposta (201)**: Pessoa criada com ID gerado
**Resposta (400)**: Erro de validação

#### Atualizar Pessoa
```http
PUT /api/v1/persons/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "nome": "João Silva Santos",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735"
}
```

**Resposta (200)**: Pessoa atualizada
**Resposta (404)**: Pessoa não encontrada
**Resposta (400)**: Erro de validação

#### Excluir Pessoa
```http
DELETE /api/v1/persons/{id}
Authorization: Bearer {token}
```

**Resposta (204)**: Pessoa excluída com sucesso
**Resposta (404)**: Pessoa não encontrada

### API v2 - Pessoas (Endereço Obrigatório)

A API v2 possui os mesmos endpoints da v1, mas com as seguintes diferenças:

1. **Endereço é obrigatório** em todas as operações
2. **URL base**: `/api/v2/persons`
3. **Modelos**: Usam `PersonV2Create` e `PersonV2Update`

#### Exemplo de Criação v2
```http
POST /api/v2/persons
Authorization: Bearer {token}
Content-Type: application/json

{
  "nome": "João Silva",
  "sexo": "Masculino",
  "email": "joao@email.com",
  "dataNascimento": "1990-01-01T00:00:00Z",
  "naturalidade": "São Paulo",
  "nacionalidade": "Brasileiro",
  "cpf": "11144477735",
  "endereco": "Rua das Flores, 123"
}
```

## ⚠️ Códigos de Status HTTP

- **200 OK**: Operação realizada com sucesso
- **201 Created**: Recurso criado com sucesso
- **204 No Content**: Recurso excluído com sucesso
- **400 Bad Request**: Erro de validação ou dados inválidos
- **401 Unauthorized**: Token inválido ou ausente
- **404 Not Found**: Recurso não encontrado
- **500 Internal Server Error**: Erro interno do servidor

## 🔍 Validações

### Campos Obrigatórios
- **Nome**: Obrigatório, máximo 100 caracteres
- **Data de Nascimento**: Obrigatória
- **CPF**: Obrigatório, 11 dígitos, formato válido e único
- **Endereço**: Obrigatório apenas na API v2, máximo 200 caracteres

### Campos Opcionais
- **Sexo**: Máximo 10 caracteres
- **Email**: Formato válido se preenchido, máximo 100 caracteres, único
- **Naturalidade**: Máximo 50 caracteres
- **Nacionalidade**: Máximo 50 caracteres

### Validações Especiais
- **CPF**: Algoritmo de validação brasileiro
- **Email**: Formato de email válido
- **Unicidade**: CPF e Email devem ser únicos

## 🧪 Exemplos de Uso

### Fluxo Completo de Uso

1. **Fazer Login**
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "admin123"}'
```

2. **Criar Pessoa (v1)**
```bash
curl -X POST "https://localhost:5001/api/v1/persons" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "sexo": "Masculino",
    "email": "joao@email.com",
    "dataNascimento": "1990-01-01T00:00:00Z",
    "naturalidade": "São Paulo",
    "nacionalidade": "Brasileiro",
    "cpf": "11144477735"
  }'
```

3. **Listar Pessoas**
```bash
curl -X GET "https://localhost:5001/api/v1/persons" \
  -H "Authorization: Bearer {token}"
```

4. **Atualizar Pessoa**
```bash
curl -X PUT "https://localhost:5001/api/v1/persons/1" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva Santos",
    "sexo": "Masculino",
    "email": "joao@email.com",
    "dataNascimento": "1990-01-01T00:00:00Z",
    "naturalidade": "São Paulo",
    "nacionalidade": "Brasileiro",
    "cpf": "11144477735"
  }'
```

5. **Excluir Pessoa**
```bash
curl -X DELETE "https://localhost:5001/api/v1/persons/1" \
  -H "Authorization: Bearer {token}"
```

## 📚 Swagger/OpenAPI

A documentação interativa da API está disponível em:
- **Swagger UI**: `https://localhost:5001/swagger`
- **OpenAPI JSON**: `https://localhost:5001/swagger/v1/swagger.json`

## 🔧 Configurações

### JWT
- **Algoritmo**: HS256
- **Expiração**: 24 horas
- **Issuer**: PersonRegistrationAPI
- **Audience**: PersonRegistrationClient

### Banco de Dados
- **Tipo**: In-Memory Database
- **Nome**: PersonRegistrationDb
- **Tabelas**:
  - `PersonsV1`: Dados da API v1 (sem endereço obrigatório)
  - `PersonsV2`: Dados da API v2 (com endereço obrigatório)
  - `Users`: Usuários para autenticação
- **Seed Data**: Usuários admin e user pré-cadastrados

### Separação de APIs
As APIs v1 e v2 são **completamente independentes**:
- ✅ **API v1**: Dados armazenados em `PersonsV1`
- ✅ **API v2**: Dados armazenados em `PersonsV2`
- ✅ **Sem interferência**: Dados de uma versão não aparecem na outra



