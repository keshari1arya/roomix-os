using System;
using System.Collections.Generic;
using FluentAssertions;
using RoomixOS.Application.Common;
using Xunit;

namespace RoomixOS.Application.Tests.Common;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class ResultTests
{
    [Fact]
    public void Success_WithValue_SetsFlags()
    {
        var r = Result<string>.Success("ok");
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be("ok");
        r.Error.Should().BeNull();
        r.ErrorCode.Should().BeNull();
    }

    [Fact]
    public void NotFound_SetsErrorAndCode()
    {
        var r = Result<int>.NotFound("missing");
        r.IsSuccess.Should().BeFalse();
        r.Value.Should().Be(0);
        r.Error.Should().Be("missing");
        r.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public void ValidationFailure_PopulatesErrors()
    {
        var errors = new List<string>{"e1","e2"};
        var r = Result<Guid>.ValidationFailure(errors);
        r.IsSuccess.Should().BeFalse();
        r.ValidationErrors.Should().BeEquivalentTo(errors);
        r.Error.Should().Be("Validation failed");
    }

    [Fact]
    public void Conflict_HasConflictCode()
    {
        var r = Result<object>.Conflict("dup");
        r.IsSuccess.Should().BeFalse();
        r.ErrorCode.Should().Be("CONFLICT");
        r.Error.Should().Be("dup");
    }

    [Fact]
    public void NoContent_SetsSuccessWithNoContentCode()
    {
        var r = Result<string>.NoContent();
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().BeNull();
        r.ErrorCode.Should().Be("NO_CONTENT");
    }

    [Fact]
    public void NonGeneric_Success()
    {
        var r = Result.Success();
        r.IsSuccess.Should().BeTrue();
        r.Error.Should().BeNull();
    }

    [Fact]
    public void NonGeneric_NotFound()
    {
        var r = Result.NotFound();
        r.IsSuccess.Should().BeFalse();
        r.ErrorCode.Should().Be("NOT_FOUND");
    }
}
