# Guia de Instalação - Person Registration System

## 📋 Pré-requisitos

### Software Necessário
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **npm** (vem com Node.js) ou **yarn**
- **Git** - [Download](https://git-scm.com/)

### Verificar Instalações
```bash
# Verificar .NET
dotnet --version

# Verificar Node.js
node --version

# Verificar npm
npm --version
```

## 🚀 Instalação Passo a Passo

### 1. Clonar o Repositório
```bash
git clone <url-do-repositorio>
cd "Seleção .Net + React"
```

### 2. Configurar o Backend (.NET)

#### 2.1 Navegar para o diretório da API
```bash
cd PersonRegistration.API
```

#### 2.2 Restaurar dependências
```bash
dotnet restore
```

#### 2.3 Executar a aplicação
```bash
dotnet run
```

A API estará disponível em:
- **HTTPS**: `https://localhost:7000`
- **Swagger**: `https://localhost:7000/swagger`

### 3. Configurar o Frontend (React)

#### 3.1 Abrir novo terminal e navegar para o frontend
```bash
cd person-registration-frontend
```

#### 3.2 Instalar dependências
```bash
npm install
```

#### 3.3 Configurar variáveis de ambiente
Crie um arquivo `.env` na raiz do projeto frontend:
```env
REACT_APP_API_URL=https://localhost:7000
```

#### 3.4 Executar a aplicação
```bash
npm start
```

A aplicação estará disponível em: `http://localhost:3000`

## 🔧 Configurações Adicionais

### Configurar HTTPS no Backend (Opcional)
Se você encontrar problemas com HTTPS, pode executar com HTTP:
```bash
dotnet run --urls "http://localhost:5000"
```

E atualizar o arquivo `.env` do frontend:
```env
REACT_APP_API_URL=http://localhost:5000
```

### Configurar Proxy no Frontend (Alternativa)
Adicione no `package.json` do frontend:
```json
{
  "proxy": "https://localhost:7000"
}
```

## 🧪 Executar Testes

### Testes do Backend
```bash
cd PersonRegistration.Tests
dotnet test
```

### Testes com Cobertura
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Testar Separação das APIs
Após executar a aplicação, teste a separação completa entre APIs v1 e v2:
1. **Criar pessoa na API v1** (sem endereço)
2. **Verificar que não aparece na API v2**
3. **Criar pessoa na API v2** (com endereço)
4. **Verificar que não aparece na API v1**

## 🔐 Credenciais de Teste

Após executar a aplicação, use estas credenciais para fazer login:

- **Admin**: `admin` / `admin123`
- **User**: `user` / `user123`

## 🐛 Solução de Problemas

### Erro de CORS
Se encontrar erros de CORS, verifique se:
1. A API está rodando na porta correta
2. O frontend está apontando para a URL correta
3. O certificado HTTPS está válido

### Erro de Certificado SSL
Para desenvolvimento local, você pode:
1. Aceitar o certificado no navegador
2. Ou executar a API com HTTP (veja configurações acima)

### Erro de Dependências
Se houver problemas com dependências:
```bash
# Backend
dotnet clean
dotnet restore

# Frontend
rm -rf node_modules package-lock.json
npm install
```

## 📱 Acessar a Aplicação

1. **Backend**: Acesse `https://localhost:7000/swagger` para ver a documentação da API
2. **Frontend**: Acesse `http://localhost:3000` para usar a interface

## 🎯 Próximos Passos

1. Faça login com as credenciais fornecidas
2. Teste as operações CRUD
3. Experimente ambas as versões da API (v1 e v2)
4. Verifique a documentação no Swagger

## 📞 Suporte

Se encontrar problemas durante a instalação, verifique:
1. Se todos os pré-requisitos estão instalados
2. Se as portas 3000 e 7000 estão livres
3. Se não há firewall bloqueando as conexões



