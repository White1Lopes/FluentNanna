using Dapper;
using FluentNanna.Business.Entities;
using FluentNanna.Business.Interfaces.Repositories;
using Npgsql;

namespace FluentNanna.Infrastructure.Postgres.Repositories;

public class AgentRepository(NpgsqlDataSource npgsqlDataSource) : IPersistenceRepository<Agent>
{
    public async Task<Agent?> AddAsync(Agent entity)
    {
        // Se a base entity usa string para o ID, geramos um Guid se estiver vazio
        var id = string.IsNullOrEmpty(entity.Id) ? Guid.NewGuid().ToString() : entity.Id;

        // O RETURNING * do Postgres devolve a linha recém-criada, 
        // assim o Dapper já mapeia e retorna o objeto pronto!
        var sql = @"
            INSERT INTO agents (Id, Name, Description, Model, SystemPrompt, Temperature, MaxTokens, CreatedAt, UpdatedAt)
            VALUES (@Id, @Name, @Description, @Model, @SystemPrompt, @Temperature, @MaxTokens, @CreatedAt, @UpdatedAt)
            RETURNING *;";

        using var connection = npgsqlDataSource.CreateConnection();

        // Passamos um objeto anônimo com os parâmetros. 
        // O Dapper cuida de sanitizar tudo para evitar SQL Injection.
        return await connection.QuerySingleOrDefaultAsync<Agent>(sql, new
        {
            Id = id,
            entity.Name,
            entity.Description,
            entity.Model,
            entity.SystemPrompt,
            entity.Temperature,
            entity.MaxTokens,
            entity.CreatedAt,
            entity.UpdatedAt
        });
    }

    public async Task<Agent?> UpdateAsync(Agent entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Id)) return null;

        var sql = @"
            UPDATE agents 
            SET Name = @Name, 
                Description = @Description, 
                Model = @Model, 
                SystemPrompt = @SystemPrompt, 
                Temperature = @Temperature, 
                MaxTokens = @MaxTokens, 
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id
            RETURNING *;";

        using var connection = npgsqlDataSource.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Agent>(sql, entity); // Passamos a entity direto!
    }

    public async Task DeleteAsync(string id)
    {
        var sql = "DELETE FROM agents WHERE Id = @Id;";
        using var connection = npgsqlDataSource.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }
}