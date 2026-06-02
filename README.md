# Vendinha API

API REST para controle de contas (dívidas) de clientes de uma vendinha.
Desenvolvida em **.NET 8** com **C#** e banco de dados **SQLite**.

---

## Tecnologias utilizadas

- .NET 8
- C#
- Entity Framework Core 8
- SQLite
- Swagger

---

## Como rodar o projeto

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022

### Passo a passo

1. Clone o repositório
```
git clone https://github.com/SEU_USUARIO/vendinha-api.git
```

2. Abra o arquivo `Vendinha.sln` no Visual Studio

3. Execute o projeto clicando em **▶ Executar**

4. O banco de dados é criado automaticamente ao iniciar

5. Acesse o Swagger em:
```
http://localhost:5000/swagger
```

---

## Endpoints

### Clientes

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/clientes?busca=nome&pagina=1` | Lista clientes |
| GET | `/api/clientes/{id}` | Busca cliente por ID |
| POST | `/api/clientes` | Cria novo cliente |
| PUT | `/api/clientes/{id}` | Atualiza cliente |
| DELETE | `/api/clientes/{id}` | Remove cliente |

### Dívidas

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/clientes/{clienteId}/dividas` | Lista dívidas de um cliente |
| POST | `/api/clientes/{clienteId}/dividas` | Cria uma dívida |
| PATCH | `/api/dividas/{dividaId}/pagar` | Marca dívida como paga |
| DELETE | `/api/dividas/{dividaId}` | Remove uma dívida |

---

## Exemplos de uso

### Criar cliente
```json
POST /api/clientes
{
  "nomeCompleto": "João da Silva",
  "cpf": "529.982.247-25",
  "dataNascimento": "1990-05-15",
  "email": "joao@email.com"
}
```

### Criar dívida
```json
POST /api/clientes/1/dividas
{
  "valor": 150.00
}
```

### Marcar dívida como paga
```
PATCH /api/dividas/1/pagar
```

---

## Regras de negócio

- Nome completo, CPF e data de nascimento são obrigatórios
- CPF deve ser válido (dígitos verificadores) e único
- E-mail é opcional, mas validado se informado
- Idade é calculada automaticamente pela data de nascimento
- Um cliente só pode ter uma dívida em aberto por vez
- A listagem ordena do cliente que mais deve para o que menos deve
- A listagem suporta busca por nome e paginação de 10 em 10

---

## Estrutura do projeto

```
Vendinha/
├── Controllers/
│   ├── ClientesController.cs
│   └── DividasController.cs
├── Data/
│   └── VendinhaDbContext.cs
├── Migrations/
├── Models/
│   ├── Cliente.cs
│   └── Divida.cs
├── Services/
│   ├── ClienteService.cs
│   └── DividaService.cs
├── Program.cs
└── Vendinha.csproj
```
