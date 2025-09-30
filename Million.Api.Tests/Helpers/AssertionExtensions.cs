using FluentAssertions;
using NUnit.Framework;
using Million.Api;

namespace Million.Api.Tests.Helpers;

public static class AssertionExtensions
{
    public static void ShouldBeSuccessful<T>(this Domain.Abstractions.Result<T> result)
    {
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
    }

    public static void ShouldBeFailure<T>(this Domain.Abstractions.Result<T> result)
    {
        result.Should().NotBeNull();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
    }

    public static void ShouldBeSuccessful(this Domain.Abstractions.Result result)
    {
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
    }

    public static void ShouldBeFailure(this Domain.Abstractions.Result result)
    {
        result.Should().NotBeNull();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNull();
    }
}