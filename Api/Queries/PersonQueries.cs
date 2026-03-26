using Api.Models;
using OperationResult;

namespace Api.Queries;

public class PersonQueries : IPersonQueries
{
    public Task<Result<PersonModel>> GetPersonAsync(int id)
    {
        var person = new PersonModel(id, "Nome", 0, "email@email.com.br");
        return Task.FromResult(Result.Success(person));
    }
}