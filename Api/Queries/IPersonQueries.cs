using Api.Models;
using OperationResult;

namespace Api.Queries;

public interface IPersonQueries
{
    Task<Result<PersonModel>> GetPersonAsync(int id);
}
