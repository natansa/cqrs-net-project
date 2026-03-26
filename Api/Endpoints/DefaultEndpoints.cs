using Api.Commands;
using Api.Models;
using Api.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OperationResult;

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
            var result = await mediator.Send(command);

            if (result.IsSuccess)
            {
                return Results.Created();
            }

            return Results.UnprocessableEntity(result.Exception);
        })
        .WithTags("person")
        .WithName("Create-Person")
        .WithDisplayName("Create Person")
        .Produces<IResult>(StatusCodes.Status201Created)
        .Produces<Exception>(StatusCodes.Status422UnprocessableEntity);

        app.MapGet("/person/{id}", async ([FromRoute] int id, IPersonQueries query) => 
        {
            var result = await query.GetPersonAsync(id);

            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }

            return Results.UnprocessableEntity(result.Exception);
        })
        .WithTags("person")
        .WithName("Get-Person")
        .WithDisplayName("Get Person")
        .Produces<PersonModel>(StatusCodes.Status200OK)
        .Produces<Exception>(StatusCodes.Status422UnprocessableEntity);
    }
}
