using Api.Commands;
using Api.Models;
using Api.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Endpoints;

public static class DefaultEndpoints
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/hello", () => "Hello World!")
           .WithTags("hello world")
           .WithName("Hello-World")
           .WithDisplayName("Hello World");

        app.MapPost("/person", async (CreatePersonCommand command, IMediator mediator) =>
        {
            var person = await mediator.Send(command);
            return Results.Created($"/person/{person.Id}", person);
        })
        .WithTags("person")
        .WithName("Create-Person")
        .WithDisplayName("Create Person")
        .Produces<PersonModel>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        app.MapGet("/person/{id:int}", async ([FromRoute] int id, IMediator mediator) =>
        {
            var person = await mediator.Send(new GetPersonByIdQuery(id));
            return Results.Ok(person);
        })
        .WithTags("person")
        .WithName("Get-Person")
        .WithDisplayName("Get Person")
        .Produces<PersonModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
