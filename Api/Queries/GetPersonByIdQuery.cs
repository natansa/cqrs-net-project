using Api.Models;
using MediatR;

namespace Api.Queries;

public record GetPersonByIdQuery(int Id) : IRequest<PersonModel>;