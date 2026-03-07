namespace FluentNanna.Business.Entities;

public class Chat : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private Chat()
    {
    }

    private Chat(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public static Result<Chat> Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Chat>.Failure(ValidationErrors.NameRequired);
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Result<Chat>.Failure(ValidationErrors.DescriptionRequired);
        }

        return Result<Chat>.Success(new Chat(name, description));
    }
}