using Api.Models;

namespace Api.Data;

public interface IPersonRepository
{
    Task<PersonModel> CreateAsync(string nome, int idade, string email, CancellationToken cancellationToken);
    Task<PersonModel?> GetByIdAsync(int id, CancellationToken cancellationToken);
}