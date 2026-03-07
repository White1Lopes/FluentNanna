namespace FluentNanna.Business.Entities;

public class Agent : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string SystemPrompt { get; private set; } = string.Empty;
    public decimal Temperature { get; private set; } = 0m;
    public int MaxTokens { get; private set; } = 0;

    private Agent()
    {
    }

    private Agent(string name, string description, string model, string systemPrompt, decimal temperature,
        int maxTokens)
    {
        Name = name;
        Description = description;
        Model = model;
        SystemPrompt = systemPrompt;
        Temperature = temperature;
        MaxTokens = maxTokens;
    }

    public static Result<Agent> Create(string name, string description, string model, string systemPrompt,
        decimal temperature, int maxTokens)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Agent>.Failure(ValidationErrors.NameRequired);
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Result<Agent>.Failure(ValidationErrors.DescriptionRequired);
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            return Result<Agent>.Failure(ValidationErrors.ModelRequired);
        }

        if (string.IsNullOrWhiteSpace(systemPrompt))
        {
            return Result<Agent>.Failure(ValidationErrors.SystemPromptRequired);
        }

        if (temperature < 0m || temperature > 2m)
        {
            return Result<Agent>.Failure(ValidationErrors.TemperatureMustBeBetween0And2);
        }

        return Result<Agent>.Success(new Agent(name, description, model, systemPrompt, temperature, maxTokens));
    }
}