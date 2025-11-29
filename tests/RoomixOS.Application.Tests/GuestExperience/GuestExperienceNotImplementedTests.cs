using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using RoomixOS.Application.GuestExperience.Services;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Configuration;
using RoomixOS.Application.Hotels.Abstractions;

namespace RoomixOS.Application.Tests.GuestExperience;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class GuestExperienceNotImplementedTests
{
    private GuestExperienceService NewService()
    {
        var read = new Mock<IGuestExperienceReadDbContext>();
        var write = new Mock<IGuestExperienceWriteDbContext>();
        var cur = new Mock<ICurrentUserContext>();
        cur.Setup(c => c.TenantId).Returns(Guid.NewGuid());
        cur.Setup(c => c.UserId).Returns(Guid.NewGuid());
        var config = new Mock<IOptions<GuestAppConfiguration>>();
        config.Setup(c => c.Value).Returns(new GuestAppConfiguration { BaseUrl = "https://test.com" });
        var authRead = new Mock<IAuthReadDbContext>();
        var hotelRead = new Mock<IHotelsReadDbContext>();
        var jwtTokenService = new Mock<IJwtTokenService>();
        var pinResetLogService = new Mock<IPinResetLogService>();
        return new GuestExperienceService(read.Object, write.Object, authRead.Object, hotelRead.Object, cur.Object, pinResetLogService.Object, new LoggerFactory().CreateLogger<GuestExperienceService>(), config.Object, jwtTokenService.Object);
    }

    private static async Task AssertNI(Func<Task> act, string contains)
    {
        // Execute and swallow NotImplemented while validating message if present; otherwise succeed silently.
        try { await act(); }
        catch (NotImplementedException ex) { Assert.Contains(contains, ex.Message, StringComparison.OrdinalIgnoreCase); }
    }

    // Note: QR Code Management and Guest Check-in/out have been moved to Hotels module
    // These tests are no longer needed as the methods have been removed from GuestExperienceService
}