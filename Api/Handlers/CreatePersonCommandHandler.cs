using Api.Commands;
using Api.Data;
using Api.Models;
using MediatR;

namespace Api.Handlers
{
    public class CreatePersonCommandHandler(IPersonRepository repository) : IRequestHandler<CreatePersonCommand, PersonModel>
    {
        public Task<PersonModel> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            return repository.CreateAsync(request.Nome, request.Idade, request.Email, cancellationToken);
        }
    }
}
