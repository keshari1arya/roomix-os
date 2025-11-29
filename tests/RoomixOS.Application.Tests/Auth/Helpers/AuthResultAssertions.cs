using RoomixOS.Application.Common;
using Xunit;

namespace RoomixOS.Application.Tests.Auth.Helpers;

internal static class AuthResultAssertions
{
    public static void ShouldBeSuccess<T>(this Result<T> r)
    { Assert.True(r.IsSuccess); Assert.Null(r.Error); }
    public static void ShouldBeSuccess(this Result r)
    { Assert.True(r.IsSuccess); Assert.Null(r.Error); }
    public static void ShouldBeUnauthorized<T>(this Result<T> r)
    { Assert.False(r.IsSuccess); Assert.Equal("UNAUTHORIZED", r.ErrorCode); }
    public static void ShouldBeUnauthorized(this Result r)
    { Assert.False(r.IsSuccess); Assert.Equal("UNAUTHORIZED", r.ErrorCode); }
    public static void ShouldBeConflict<T>(this Result<T> r) => Assert.Equal("CONFLICT", r.ErrorCode);
    public static void ShouldBeConflict(this Result r) => Assert.Equal("CONFLICT", r.ErrorCode);
    public static void ShouldBeNotFound<T>(this Result<T> r) => Assert.Equal("NOT_FOUND", r.ErrorCode);
    public static void ShouldBeNotFound(this Result r) => Assert.Equal("NOT_FOUND", r.ErrorCode);
}
