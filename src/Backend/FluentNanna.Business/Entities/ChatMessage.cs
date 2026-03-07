namespace FluentNanna.Business.Entities;

public class ChatMessage : BaseEntity
{
    public string ChatId { get; private set; } = string.Empty;
    public string? AgentId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;

    private ChatMessage()
    {
    }

    private ChatMessage(string chatId, string? agentId, string content, string role)
    {
        ChatId = chatId;
        AgentId = agentId;
        Content = content;
        Role = role;
    }

    public static Result<ChatMessage> Create(string chatId, string? agentId, string content, string role)
    {
        if (string.IsNullOrWhiteSpace(chatId))
        {
            return Result<ChatMessage>.Failure(ValidationErrors.ChatIdRequired);
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Result<ChatMessage>.Failure(ValidationErrors.ContentRequired);
        }

        if (string.IsNullOrWhiteSpace(role))
        {
            return Result<ChatMessage>.Failure(ValidationErrors.RoleRequired);
        }

        return Result<ChatMessage>.Success(new ChatMessage(chatId, agentId, content, role));
    }
}