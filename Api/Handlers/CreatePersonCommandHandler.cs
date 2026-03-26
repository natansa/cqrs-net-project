using Api.Commands;
using MediatR;
using OperationResult;

namespace Api.Handlers
{
    public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, Result>
    {
        public Task<Result> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            return Result.Success();
        }
    }
}
