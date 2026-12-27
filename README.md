# DevBBQ

API REST para organizar churrascos, cadastrar participantes e acompanhar o total de contribuições. O projeto foi criado para praticar C#, ASP.NET Core e Entity Framework Core.

## Funcionalidades

- Cadastrar, consultar, atualizar e excluir churrascos.
- Listar churrascos e filtrar por parte do título, sem distinguir maiúsculas de minúsculas.
- Cadastrar, consultar e remover participantes de um churrasco.
- Informar o valor da contribuição de cada participante.
- Consultar os detalhes do churrasco, a lista de participantes e o total arrecadado.

## Tecnologias

- .NET 10 e ASP.NET Core
- Entity Framework Core 10 com o provedor InMemory
- Swagger UI e OpenAPI com Swashbuckle

## Como executar

Com o **SDK do .NET 10** instalado, rode na raiz do repositório:

```bash
dotnet build DevBBQ.sln
dotnet run --project DevBBQ.API --no-build -- --environment Development
```

Com a API rodando, abra o [Swagger](http://localhost:5000/swagger/index.html). Se o terminal mostrar outra porta na linha `Now listening on`, use o endereço exibido e acrescente `/swagger`.

O banco é **em memória**. Os dados cadastrados durante o uso são descartados quando a API reinicia. Para testar uma sequência de requisições no Swagger, mantenha a API rodando entre elas.

## Testes

```bash
dotnet test DevBBQ.sln
```

Os testes chamam a API real por HTTP, com um banco em memória vazio para cada teste. Não é preciso deixar a API rodando. O GitHub Actions também os executa em cada pull request e em cada mudança na `main`.

## Rotas

### Churrascos

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/api/BBQ` | Lista os churrascos. Aceita o parâmetro opcional `query`. |
| `POST` | `/api/BBQ` | Cria um churrasco e devolve seu endereço no cabeçalho `Location`. |
| `GET` | `/api/BBQ/{id}` | Consulta os detalhes, os participantes e os totais. |
| `PUT` | `/api/BBQ/{id}` | Atualiza o título, a descrição e a data do churrasco. |
| `DELETE` | `/api/BBQ/{id}` | Exclui o churrasco e os seus participantes. |

O `PUT` usa o ID da URL. Se o corpo incluir `id`, ele deve ser igual ao da URL. IDs diferentes retornam `400`. Um churrasco inexistente retorna `404`.

### Participantes

Nas rotas abaixo, `{id}` identifica o churrasco e `{participantId}` identifica o participante.

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/api/BBQ/{id}/bbqparticipants` | Cadastra um participante e devolve seu endereço no cabeçalho `Location`. |
| `GET` | `/api/BBQ/{id}/bbqparticipants/{participantId}` | Consulta um participante do churrasco indicado. |
| `DELETE` | `/api/BBQ/{id}/bbqparticipants/{participantId}` | Remove um participante do churrasco indicado. |

O cadastro retorna `404` se o churrasco não existir. A consulta e a remoção retornam `404` se o participante não for encontrado naquele churrasco. Uma remoção bem-sucedida retorna `204`.

## Exemplo de filtro

```http
GET /api/BBQ?query=quintal
```

O filtro encontra títulos como `Churrasco no Quintal`. `quintal`, `Quintal` e `QUINTAL` produzem o mesmo resultado. Sem `query`, a API lista todos os churrascos. Se nenhum título corresponder ao termo, a API retorna `200` com `[]`.

## Estrutura do projeto

| Projeto | Responsabilidade |
| --- | --- |
| `DevBBQ.API` | Controllers, rotas HTTP, configuração do Swagger e injeção de dependências. |
| `DevBBQ.Application` | Serviços e modelos de entrada e saída. |
| `DevBBQ.Core` | Entidades de churrasco e participante. |
| `DevBBQ.Infrastructure` | Contexto do EF Core e mapeamento da relação entre churrascos e participantes. |
| `DevBBQ.API.Tests` | Testes de integração das rotas de churrascos e participantes, em `tests/`. |
