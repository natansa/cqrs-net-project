using MediatR;
using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.Commands;

public record CreatePersonCommand(
    [property: Required(ErrorMessage = "Nome obrigatorio.")]
    [property: StringLength(120, ErrorMessage = "Nome deve ter no maximo 120 caracteres.")]
    string Nome,
    [property: Range(0, 130, ErrorMessage = "Idade deve estar entre 0 e 130.")]
    int Idade,
    [property: Required(ErrorMessage = "Email obrigatorio.")]
    [property: EmailAddress(ErrorMessage = "Email invalido.")]
    string Email) : IRequest<PersonModel>;