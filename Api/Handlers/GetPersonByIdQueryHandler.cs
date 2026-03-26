using Api.Data;
using Api.Models;
using Api.Queries;
using MediatR;

namespace Api.Handlers;

public class GetPersonByIdQueryHandler(IPersonRepository repository) : IRequestHandler<GetPersonByIdQuery, PersonModel>
{
    public async Task<PersonModel> Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
    {
        var person = await repository.GetByIdAsync(request.Id, cancellationToken);
        return person ?? throw new KeyNotFoundException($"Pessoa com id {request.Id} nao encontrada.");
    }
}

