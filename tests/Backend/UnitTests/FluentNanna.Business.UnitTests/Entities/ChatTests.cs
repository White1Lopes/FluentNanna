using AwesomeAssertions;
using FluentNanna.Business.Entities;

namespace FluentNanna.Business.UnitTests.Entities;

public class ChatTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var name = "Test Chat";
        var description = "Test Description";

        // Act
        var result = Chat.Create(name, description);

        // Assert
        result.IsSuccess.Should().Be(true);
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be(name);
        result.Data.Description.Should().Be(description);
    }

    [Fact]
    public void Create_WithInvalidData_ReturnsFailure()
    {
        // Arrange
        var name = "";
        var description = "Test Description";

        // Act
        var result = Chat.Create(name, description);

        // Assert
        result.IsSuccess.Should().Be(false);
        result.Data.Should().BeNull();
        result.Errors.Should().HaveCount(1);
        result.Errors.Should().Contain(ValidationErrors.NameRequired);
    }
}