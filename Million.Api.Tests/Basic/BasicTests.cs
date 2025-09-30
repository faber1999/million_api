using FluentAssertions;
using NUnit.Framework;

namespace Million.Api.Tests.Basic;

[TestFixture]
public class BasicTests
{
    [Test]
    public void SimpleTest_ShouldPass()
    {
        // Arrange
        var a = 2;
        var b = 3;
        
        // Act
        var result = a + b;
        
        // Assert
        result.Should().Be(5);
    }

    [Test]
    public void StringTest_ShouldPass()
    {
        // Arrange
        var text = "Hello World";
        
        // Act
        var length = text.Length;
        
        // Assert
        length.Should().Be(11);
        text.Should().Contain("World");
    }
}