using System.Text.Json;
using FluentNanna.Business.Entities;
using FluentNanna.Business.Interfaces.Repositories;
using FluentNanna.Infrastructure.Postgres.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();


builder.Services.AddScoped<IPersistenceRepository<Agent>, AgentRepository>();
builder.Services.AddNpgsqlDataSource(builder.Configuration.GetConnectionString("DefaultConnection")
                                     ?? throw new ArgumentNullException("Connection string not found."));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/agent", async (IPersistenceRepository<Agent> persistenceRepository,
    CreateAgentRequest request) =>
{
    var agentResult = Agent.Create(request.Name, request.Description, request.Model, request.SystemPrompt,
        request.Temperature, request.MaxTokens);

    if (!agentResult.IsSuccess)
        return Results.BadRequest(agentResult.Errors.FirstOrDefault());


    var agent = await persistenceRepository.AddAsync(agentResult.Data);

    return Results.Ok(agent);
});

app.Run();


public record struct CreateAgentRequest(
    string Name,
    string Description,
    string Model,
    string SystemPrompt,
    decimal Temperature,
    int MaxTokens);