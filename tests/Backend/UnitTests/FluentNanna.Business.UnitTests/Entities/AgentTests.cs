using AwesomeAssertions;
using FluentNanna.Business.Entities;


namespace FluentNanna.Business.UnitTests.Entities;

public class AgentTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var name = "Test Agent";
        var description = "Test Description";
        var model = "Test Model";
        var systemPrompt = "Test System Prompt";
        var temperature = 0.5m;
        var maxTokens = 100;

        // Act
        var result = Agent.Create(name, description, model, systemPrompt, temperature, maxTokens);

        // Assert
        result.IsSuccess.Should().Be(true);
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be(name);
        result.Data.Description.Should().Be(description);
        result.Data.Model.Should().Be(model);
        result.Data.SystemPrompt.Should().Be(systemPrompt);
        result.Data.Temperature.Should().Be(temperature);
        result.Data.MaxTokens.Should().Be(maxTokens);
    }

    [Fact]
    public void Create_WithInvalidData_ReturnsFailure()
    {
        // Arrange
        var name = "";
        var description = "Test Description";
        var model = "Test Model";
        var systemPrompt = "Test System Prompt";
        var temperature = 0.5m;
        var maxTokens = 100;

        // Act
        var result = Agent.Create(name, description, model, systemPrompt, temperature, maxTokens);

        // Assert
        result.IsSuccess.Should().Be(false);
        result.Data.Should().BeNull();
        result.Errors.Should().HaveCount(1);
        result.Errors.Should().Contain(ValidationErrors.NameRequired);
    }
}