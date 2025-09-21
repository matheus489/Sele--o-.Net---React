# Person Registration System

Sistema completo de cadastro de pessoas desenvolvido com .NET 8 e React 18, incluindo autenticação JWT, versionamento de API e interface moderna.

## 🚀 Funcionalidades

### Backend (.NET 8)
- ✅ API REST com operações CRUD completas
- ✅ Autenticação JWT com usuários pré-cadastrados
- ✅ Versionamento de API (v1 e v2) com tabelas separadas
- ✅ Validação de CPF com algoritmo brasileiro
- ✅ Banco de dados em memória (In-Memory Database)
- ✅ Documentação automática com Swagger
- ✅ Testes automatizados com XUnit (cobertura > 80%)
- ✅ Middleware de autenticação personalizado
- ✅ Separação completa entre APIs v1 e v2

### Frontend (React 18)
- ✅ Interface moderna e responsiva com Tailwind CSS
- ✅ Autenticação JWT integrada
- ✅ Operações CRUD completas
- ✅ Suporte a ambas as versões da API
- ✅ Validação de formulários
- ✅ Busca e filtros
- ✅ Design responsivo

## 📋 Especificações Técnicas

### Dados da Pessoa
- **Nome**: obrigatório
- **Sexo**: opcional
- **E-mail**: opcional, validado se preenchido
- **Data de Nascimento**: obrigatória, validada
- **Naturalidade**: opcional
- **Nacionalidade**: opcional
- **CPF**: obrigatório, validado (formato e unicidade)
- **Endereço**: obrigatório apenas na API v2

### Versões da API
- **v1**: Endereço opcional
- **v2**: Endereço obrigatório

## 🛠️ Tecnologias Utilizadas

### Backend
- .NET 8
- Entity Framework Core
- JWT Authentication
- Swagger/OpenAPI
- XUnit (Testes)
- FluentValidation

### Frontend
- React 18
- TypeScript
- Tailwind CSS
- React Hook Form
- Axios
- React Router
- Lucide React (Ícones)

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK
- Node.js 18+
- npm ou yarn

### Backend

1. Navegue até o diretório da API:
```bash
cd PersonRegistration.API
```

2. Restaure as dependências:
```bash
dotnet restore
```

3. Execute a aplicação:
```bash
dotnet run
```

A API estará disponível em:
- HTTPS: `https://localhost:5001`
- Swagger: `https://localhost:5001/swagger`

### Frontend

1. Navegue até o diretório do frontend:
```bash
cd person-registration-frontend
```

2. Instale as dependências:
```bash
npm install
```

3. Execute a aplicação:
```bash
npm start
```

A aplicação estará disponível em: `http://localhost:3000`

## 🔐 Credenciais de Acesso

### Usuários Pré-cadastrados
- **Admin**: `admin` / `admin123`
- **User**: `user` / `user123`

## 📚 Documentação da API

### Endpoints Principais

#### Autenticação
- `POST /api/auth/login` - Login

#### API v1
- `GET /api/v1/persons` - Listar pessoas
- `GET /api/v1/persons/{id}` - Buscar pessoa por ID
- `GET /api/v1/persons/cpf/{cpf}` - Buscar pessoa por CPF
- `POST /api/v1/persons` - Criar pessoa
- `PUT /api/v1/persons/{id}` - Atualizar pessoa
- `DELETE /api/v1/persons/{id}` - Excluir pessoa

#### API v2
- `GET /api/v2/persons` - Listar pessoas
- `GET /api/v2/persons/{id}` - Buscar pessoa por ID
- `GET /api/v2/persons/cpf/{cpf}` - Buscar pessoa por CPF
- `POST /api/v2/persons` - Criar pessoa (endereço obrigatório)
- `PUT /api/v2/persons/{id}` - Atualizar pessoa (endereço obrigatório)
- `DELETE /api/v2/persons/{id}` - Excluir pessoa

### Autenticação
Todos os endpoints (exceto login) requerem autenticação JWT:
```
Authorization: Bearer {token}
```

## 🧪 Testes

### Executar Testes do Backend
```bash
cd PersonRegistration.Tests
dotnet test
```

### Cobertura de Código
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 📁 Estrutura do Projeto

```
PersonRegistration/
├── PersonRegistration.API/          # Backend .NET
│   ├── Controllers/                 # Controllers da API
│   ├── Models/                      # Modelos de dados
│   ├── Services/                    # Serviços de negócio
│   ├── Data/                        # Contexto do Entity Framework
│   ├── DTOs/                        # Data Transfer Objects
│   ├── Middleware/                  # Middleware personalizado
│   └── Extensions/                  # Extensões de configuração
├── PersonRegistration.Tests/        # Testes unitários
│   ├── Services/                    # Testes de serviços
│   └── Controllers/                 # Testes de integração
└── person-registration-frontend/    # Frontend React
    ├── src/
    │   ├── components/              # Componentes React
    │   ├── contexts/                # Contextos (Auth)
    │   ├── services/                # Serviços de API
    │   ├── types/                   # Tipos TypeScript
    │   └── config/                  # Configurações
    └── public/                      # Arquivos públicos
```

## 🔧 Configurações

### Variáveis de Ambiente

#### Backend
- `Jwt:Key` - Chave secreta para JWT
- `Jwt:Issuer` - Emissor do token
- `Jwt:Audience` - Audiência do token

#### Frontend
- `REACT_APP_API_URL` - URL da API backend

## 🚀 Deploy

### Backend
A aplicação pode ser deployada em qualquer provedor de nuvem que suporte .NET 8:
- Azure App Service
- AWS Elastic Beanstalk
- Google Cloud Run
- Heroku

### Frontend
O frontend pode ser deployado em:
- Vercel
- Netlify
- AWS S3 + CloudFront
- Azure Static Web Apps

## 💾 Sobre o Banco de Dados

### Por que In-Memory Database ao invés de H2?

**Decisão Técnica**: Utilizei o **In-Memory Database** do Entity Framework Core ao invés do H2 pelas seguintes razões:

#### ✅ **Vantagens do In-Memory Database**:
1. **Zero Configuração**: Não requer instalação de servidor de banco
2. **Performance**: Extremamente rápido para desenvolvimento e testes
3. **Simplicidade**: Ideal para processos seletivos e demonstrações
4. **Compatibilidade**: Funciona perfeitamente com .NET e Entity Framework
5. **Portabilidade**: A aplicação roda em qualquer ambiente sem dependências externas

#### ❌ **Desvantagens do H2**:
1. **Complexidade**: Requer configuração adicional de connection string
2. **Dependências**: Necessita de driver JDBC e configuração específica
3. **Portabilidade**: Pode gerar problemas em diferentes ambientes
4. **Overhead**: Adiciona complexidade desnecessária para o escopo do projeto

#### 🎯 **Para Produção**:
Em ambiente de produção, recomendo:
- **SQL Server** (para aplicações .NET enterprise)
- **PostgreSQL** (para soluções open-source)
- **Azure SQL Database** (para aplicações cloud)

### 📊 **Estrutura Atual**:
- **PersonsV1**: Tabela para API v1 (sem endereço obrigatório)
- **PersonsV2**: Tabela para API v2 (com endereço obrigatório)
- **Users**: Tabela de usuários para autenticação

## 📝 Licença

Este projeto foi desenvolvido como parte de um processo seletivo.

## 👨‍💻 Desenvolvedor

Desenvolvido com ❤️ usando as melhores práticas de desenvolvimento.



