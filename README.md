#   🚀 Desafio Técnico — Desenvolvedor C# / .NET

## 📌 Contexto

Você fará parte de um time que desenvolve APIs RESTful em **C# com .NET 8**, seguindo Clean Architecture.

Este projeto simula um pequeno sistema de gestão de produtos de uma loja de roupas.
A estrutura já está criada e parte do código já está implementado como referência.  
**👉 Sua tarefa é completar a implementação do CRUD de Produtos.**

---

## 🧱 Estrutura do Projeto

```
TesteVeste/
├── docs/
│   ├── images/                     → Imagens
├── src/
│   ├── TesteVeste.Domain/          → Entidades e interfaces de repositório
│   ├── TesteVeste.Application/     → Serviços, DTOs e interfaces de serviço
│   ├── TesteVeste.Infrastructure/  → EF Core InMemory, repositórios concretos
│   └── TesteVeste.API/             → Controllers ASP.NET Core + Scalar
└── tests/
    └── TesteVeste.Tests/           → Testes unitários (xUnit + Moq)
```

> **Arquivos de referência** — estão completamente implementados para você consultar:
> - `CategoriaService.cs` → veja como implementar `ProdutoService.cs`
> - `CategoriaRepository.cs` → veja como implementar `ProdutoRepository.cs`
> - `CategoriasController.cs` → veja como implementar `ProdutosController.cs`

---

## 🛠️ Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Git

---

## ▶️ Como rodar

```bash
# Clonar o projeto
git clone https://github.com/Denis-Moreira/TesteJunior.git
cd TesteVeste

# Rodar a API (sem precisar de banco de dados)
dotnet run --project src/TesteVeste.API
```

## 🌐 Acessar a documentação da API
```
# Acessar a documentação da API (Scalar)
# http://localhost:5285/scalar/v1
```

> **Autenticação:** todos os endpoints exigem Bearer token JWT.
> Obtenha o token primeiro:
> ```
> POST /api/auth/token
> { "usuario": "admin", "senha": "123456" }
> ```
> No Scalar, clique em **Authentication → Bearer** e cole o token retornado.

---
### 🔥 Para melhor entendimento
![Estrutura Clean Architecture](docs/images/estrutura-clean-architecture.png)
![Fluxo Clean Architecture](docs/images/fluxo-aplicacao-clean-architecture.png)
---
## 👉 O que foi implementado

### 1. `ProdutoService.cs` — Application/Services

Implemente os métodos do serviço respeitando as **regras de negócio**:

| # | Regra ||
|---|-------|---|
| 1 | Nome é **obrigatório** e deve ter no máximo **100 caracteres** | ✅ |
| 2 | Preço deve ser **maior que zero** | ✅ |
| 3 | Não pode existir dois produtos com o **mesmo nome** (ignorar maiúsculas/minúsculas) | ✅ |
| 4 | Produto **inativo** não pode ser editado (`UpdateAsync` deve falhar) | ✅ | 
| 5 | O `DeleteAsync` é um **soft delete**: apenas define `Ativo = false` |✅|

### 2. `ProdutoRepository.cs` — Infrastructure/Repositories

Implemente as consultas usando **Entity Framework Core** com o banco de dados **InMemory**.

### 3. `ProdutosController.cs` — API/Controllers

Implemente os endpoints REST:

| Método | Rota | Descrição | Status esperado |  |
|--------|------|-----------|-----------------|---|
| GET | `/api/produtos?pagina=1&tamanhoPagina=10` | Lista paginada | 200 | ✅ |
| GET | `/api/produtos/{id}` | Produto por Id | 200 / 404 | ✅ |
| POST | `/api/produtos` | Criar produto | 201 / 400 | ✅ |
| PUT | `/api/produtos/{id}` | Atualizar produto | 200 / 400 / 404 | ✅ |
| DELETE | `/api/produtos/{id}` | Desativar produto | 204 / 404 | ✅ |
## Overview Scalar
![OverView Scalar](docs/images/over-view-scalar.png)

---

## 🧩 Critério de avaliação

Execute os testes ao finalizar:

```bash
dotnet test
```

**Todos os testes devem passar** (`dotnet test` deve exibir `Passed!`).

Os testes cobrem:
- Busca por Id (existente e inexistente)
- Listagem paginada
- Criação com dados válidos e inválidos (nome vazio, preço zero/negativo, nome duplicado, nome longo)
- Atualização com produto inexistente e produto inativo
- Exclusão (soft delete) com produto existente e inexistente
### 👁‍🗨 Output de Testes Unitários
![OutPut Tests](docs/images/out-put-tests.png)
---

## 🏁 Conclusão do Projeto

Este projeto foi desenvolvido com o objetivo de avaliar o desempenho técnico dos estudantes bolsistas do projeto Growdev - Veste Tech, fazendo parte de uma seletiva para uma oportunidade na VESTE S/A.

Durante o desenvolvimento, foram aplicados conceitos como:

- Clean Architecture  
- SOLID  
- Validações de regras de negócio  
- Testes unitários  

---

## 🚀 Funcionalidades implementadas

- ✅ CREATE - Criação de produtos  
- ✅ READ - Consulta de produtos  
- ✅ UPDATE - Atualização de produtos  
- ✅ DELETE - Remoção de produtos  

---

## 🧠 Aprendizados

### 📌 Clean Architecture
- Compreensão da separação de responsabilidades entre as camadas:
  - Domain  
  - Application  
  - Infrastructure  
  - Presentation  

- Aplicação de padrões de comunicação como:
  - CommandResult  
  - PagedResult  

- Melhoria na escrita de testes unitários e organização de código

---

### 📌 Tecnologias e padrões utilizados
- C# e .NET 8  
- Visual Studio Code  
- Banco de dados em memória  
- Autenticação JWT (já previamente implementada)  
- Testes unitários com xUnit e Moq  

---

### 📌 Desafios enfrentados
- Utilização do Entity Framework  
- Escrita e ajuste de testes unitários  
- Organização de mocks em cenários complexos  

---

## 🧪 Testes

- Testes unitários implementados para serviços da aplicação  
- Uso de xUnit e Moq para simulação de dependências  
- Validação de regras de negócio e retornos do CommandResult  
- Ajustes contínuos conforme evolução da regra de negócio  

---

## 📌 Considerações finais

### 💡 Conclusão pessoal sobre o projeto

O projeto ampliou significativamente meu conhecimento em Clean Architecture e separação de responsabilidades. O desacoplamento das camadas foi realizado por meio de interfaces, garantindo baixo acoplamento e maior testabilidade.

Também foi possível compreender melhor o funcionamento do .NET no uso de configurações e variáveis de ambiente, seguindo a ordem:

#### ⚙️ Ordem de Prioridade das Configurações no .NET

→ appsettings.json  
→ appsettings.{Environment}.json  
→ User Secrets (em Development)  
→ Variáveis de ambiente  
→ Argumentos de linha de comando  

📌 Regra importante:  
O último valor carregado sobrescreve os anteriores.


Além disso, a utilização de testes unitários foi essencial para garantir a confiabilidade das regras de negócio e facilitar a manutenção do código.

---

### 🚀 Possíveis melhorias futuras

- Implementação de um middleware global de tratamento de erros  
- Melhoria na cobertura de testes unitários  
- Implementação de paginação e filtros avançados nas consultas  
- Evolução para um padrão CQRS completo  

🔥 CQRS completo (evolução futura)
Separação total:

Commands → escrita

Queries → leitura

---

### 📈 Evolução da arquitetura

A evolução do projeto trouxe maior entendimento sobre:

- Organização de código em camadas bem definidas  
- Uso de interfaces para desacoplamento  
- Importância de testes para validação de regras de negócio  
- Integração entre domínio, aplicação e infraestrutura de forma coesa  