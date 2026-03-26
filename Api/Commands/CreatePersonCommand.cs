using MediatR;
using OperationResult;

namespace Api.Commands;

public record CreatePersonCommand(string Nome, int Idade, string Email) : IRequest<Result>;

