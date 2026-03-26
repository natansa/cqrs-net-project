using Api.Models;
using System.Collections.Concurrent;
using System.Threading;

namespace Api.Data;

public class InMemoryPersonRepository : IPersonRepository
{
    private readonly ConcurrentDictionary<int, PersonModel> _people = new();
    private int _nextId;

    public Task<PersonModel> CreateAsync(string nome, int idade, string email, CancellationToken cancellationToken)
    {
        var id = Interlocked.Increment(ref _nextId);
        var person = new PersonModel(id, nome, idade, email);
        _people[id] = person;
        return Task.FromResult(person);
    }

    public Task<PersonModel?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        _people.TryGetValue(id, out var person);
        return Task.FromResult(person);
    }
}