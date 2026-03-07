using AwesomeAssertions;
using FluentNanna.Business.Entities;

namespace FluentNanna.Business.UnitTests.Entities;

public class ChatMessageTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var chatId = Guid.CreateVersion7().ToString();
        var agentId = Guid.CreateVersion7().ToString();
        var content = "Test Content";
        var role = "Test Role";

        // Act
        var result = ChatMessage.Create(chatId, agentId, content, role);

        // Assert
        result.IsSuccess.Should().Be(true);
        result.Data.Should().NotBeNull();
        result.Data.ChatId.Should().Be(chatId);
        result.Data.AgentId.Should().Be(agentId);
        result.Data.Content.Should().Be(content);
        result.Data.Role.Should().Be(role);
    }

    [Fact]
    public void Create_WithInvalidData_ReturnsFailure()
    {
        // Arrange
        var chatId = "";
        var agentId = Guid.CreateVersion7().ToString();
        var content = "Test Content";
        var role = "Test Role";

        // Act
        var result = ChatMessage.Create(chatId, agentId, content, role);

        // Assert
        result.IsSuccess.Should().Be(false);
        result.Data.Should().BeNull();
        result.Errors.Should().HaveCount(1);
        result.Errors.Should().Contain(ValidationErrors.ChatIdRequired);
    }
}