namespace FluentNanna.Business;

public static class ValidationErrors
{
    public const string NameRequired = "Name is required";
    public const string DescriptionRequired = "Description is required";
    public const string ModelRequired = "Model is required";
    public const string SystemPromptRequired = "System prompt is required";
    public const string TemperatureMustBeBetween0And2 = "Temperature must be between 0 and 2";
    public const string ChatIdRequired = "Chat ID is required";
    public const string ContentRequired = "Content is required";
    public const string RoleRequired = "Role is required";
}