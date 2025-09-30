using FluentAssertions;
using NUnit.Framework;

namespace Million.Api.Tests.Simple;

[TestFixture]
public class BasicCompilationTests
{
    [Test]
    public void SimpleTest_ShouldPass()
    {
        // Arrange
        var expected = "Hello World";
        
        // Act
        var actual = "Hello World";
        
        // Assert
        actual.Should().Be(expected);
    }

    [Test]
    public void NumericTest_ShouldPass()
    {
        // Arrange
        var a = 5;
        var b = 3;
        
        // Act
        var result = a + b;
        
        // Assert
        result.Should().Be(8);
    }

    [Test]
    public void BooleanTest_ShouldPass()
    {
        // Arrange
        var condition = true;
        
        // Act & Assert
        condition.Should().BeTrue();
    }
}