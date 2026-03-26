# CQRS Project (Demo com MediatR)

Exemplo simples de CQRS usando Minimal API + MediatR + validacao nativa do .NET 10.

## Objetivo

Demonstrar separacao entre escrita (Command) e leitura (Query) com handlers independentes.

## Stack

- .NET 10
- C# 14
- Minimal API
- MediatR
- Data Annotations (validacao nativa)

## Fluxo CQRS no projeto

- **CreatePersonCommand** (write): cria uma pessoa em repositorio em memoria.
- **GetPersonByIdQuery** (read): busca pessoa por id no repositorio em memoria.
- **ValidationBehavior**: valida comandos no pipeline do MediatR com Data Annotations.
- **GlobalExceptionHandler**: converte excecoes em respostas HTTP padronizadas.

## Endpoints

- `POST /person`
  - Body:
    ```json
    {
      "nome": "Natan",
      "idade": 30,
      "email": "natan@email.com"
    }
    ```
  - Retorno: `201 Created` com `Location: /person/{id}` e payload criado.

- `GET /person/{id}`
  - Retorno: `200 OK` com pessoa quando existir.
  - Retorno: `404 Not Found` quando nao existir.

## Como executar

```bash
dotnet restore
dotnet run --project Api
```

Abra o swagger em:

- `https://localhost:xxxx/swagger`
