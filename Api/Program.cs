using Api.Behaviors;
using Api.Data;
using Api.Endpoints;
using Api.Exceptions;
using Swashbuckle.AspNetCore.SwaggerUI;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IPersonRepository, InMemoryPersonRepository>();
builder.Services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); });
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidation();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((document, _, _) =>
{
    document.Info = new()
    {
        Title = "CQRS Project",
        Version = "v1",
        Description = "A simple CQRS project using .NET 10 and C# 14."
    };

    return Task.CompletedTask;
}));

var app = builder.Build();
app.MapOpenApi();
app.UseSwaggerUI(s => 
{
    s.SwaggerEndpoint("/openapi/v1.json", "CQRS Project");
    s.DisplayRequestDuration();
    s.DocExpansion(DocExpansion.Full);
    s.EnableDeepLinking();
    s.ShowExtensions();
    s.ShowCommonExtensions();
});

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.MapEndpoints();
await app.RunAsync();