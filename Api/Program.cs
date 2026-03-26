using Api.Endpoints;
using Api.Queries;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IPersonQueries, PersonQueries>();
builder.Services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); });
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
app.MapEndpoints();
await app.RunAsync();