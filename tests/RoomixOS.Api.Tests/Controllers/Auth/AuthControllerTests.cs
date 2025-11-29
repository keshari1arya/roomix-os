using Xunit;
using Moq;
using RoomixOS.Api.Controllers.Auth;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using RoomixOS.Application.Abstractions;

namespace RoomixOS.Api.Tests.Controllers
{
    [Trait("Category", "Unit")]
    [Trait("Speed", "Fast")]
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<ICurrentUserContext> _currentUserContextMock;
        private readonly Mock<ILogger<AuthController>> _loggerMock;
        private readonly AuthController _authController;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _currentUserContextMock = new Mock<ICurrentUserContext>();
            _loggerMock = new Mock<ILogger<AuthController>>();
            _authController = new AuthController(_authServiceMock.Object, _currentUserContextMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsOk()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "testuser@example.com",
                Password = "password123",
                RememberMe = true
            };

            var response = new LoginResponse
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                TokenType = "Bearer",
                User = new UserResponse
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Test",
                    LastName = "User",
                    Email = "testuser@example.com",
                    IsActive = true,
                    EmailVerified = true,
                    CreatedAt = DateTime.UtcNow,
                    Roles = new List<RoleResponse>()
                }
            };

            _authServiceMock.Setup(s => s.LoginAsync(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<LoginResponse>.Success(response));

            // Act
            var result = await _authController.Login(request, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var resultValue = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.Equal(response, resultValue);
        }

        [Fact]
        public async Task Login_WithInvalidRequest_ReturnsBadRequest()
        {
            // Arrange
            var request = new LoginRequest { Email = "", Password = "" };
            var cancellationToken = new CancellationToken();
            _authServiceMock.Setup(s => s.LoginAsync(request, cancellationToken))
                .ReturnsAsync(Result<LoginResponse>.Failure("Invalid request", "BAD_REQUEST"));

            // Act
            var result = await _authController.Login(request, cancellationToken);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errorObj = badRequestResult.Value;
            Assert.NotNull(errorObj);
            var errorCodeProp = errorObj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(errorCodeProp);
            Assert.Equal("BAD_REQUEST", errorCodeProp!.GetValue(errorObj));
        }

        [Fact]
        public async Task Login_WhenUnauthorized_ReturnsUnauthorized()
        {
            // Arrange
            var request = new LoginRequest { Email = "unauthorized@example.com", Password = "password" };
            var cancellationToken = new CancellationToken();
            _authServiceMock.Setup(s => s.LoginAsync(request, cancellationToken))
                .ReturnsAsync(Result<LoginResponse>.Failure("Unauthorized", "UNAUTHORIZED"));

            // Act
            var result = await _authController.Login(request, cancellationToken);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
            var unauthorizedObj = unauthorizedResult.Value;
            Assert.NotNull(unauthorizedObj);
            var unauthorizedCodeProp = unauthorizedObj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(unauthorizedCodeProp);
            Assert.Equal("UNAUTHORIZED", unauthorizedCodeProp!.GetValue(unauthorizedObj));
        }

    // Exception path intentionally not tested (would require global exception handling middleware)

        [Fact]
        public async Task Logout_WithValidUserId_ReturnsNoContent()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var cancellationToken = new CancellationToken();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.LogoutAsync(userId, cancellationToken))
                .ReturnsAsync(Result.Success());

            // Act
            var result = await _authController.Logout(cancellationToken);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Logout_WithNonExistentUser_ReturnsNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var cancellationToken = new CancellationToken();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.LogoutAsync(userId, cancellationToken))
                .ReturnsAsync(Result.Failure("User not found", "NOT_FOUND"));

            // Act
            var result = await _authController.Logout(cancellationToken);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var notFoundObj = notFoundResult.Value;
            Assert.NotNull(notFoundObj);
            var notFoundCodeProp = notFoundObj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(notFoundCodeProp);
            Assert.Equal("NOT_FOUND", notFoundCodeProp!.GetValue(notFoundObj));
        }

    // Logout exception path omitted for same reason as above

        [Fact]
        public async Task Register_WithValidRequest_ReturnsCreatedResult()
        {
            // Arrange
            var request = new RegisterUserRequest
            {
                Email = "newuser@example.com",
                Password = "password123",
                ConfirmPassword = "password123",
                FirstName = "New",
                LastName = "User"
            };
            var response = new UserResponse
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailVerified = true,
                Roles = new List<RoleResponse>()
            };
            _authServiceMock.Setup(s => s.RegisterAsync(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<UserResponse>.Success(response));

            // Act
            var result = await _authController.Register(request, CancellationToken.None);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var resultValue = Assert.IsType<UserResponse>(createdResult.Value);
            Assert.Equal(response, resultValue);
        }

        [Fact]
        public async Task RefreshToken_WithValidRequest_ReturnsOkResult()
        {
            // Arrange
            var request = new RefreshTokenRequest { RefreshToken = "valid-refresh-token" };
            var response = new RefreshTokenResponse
            {
                AccessToken = "new-access-token",
                RefreshToken = "new-refresh-token",
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                TokenType = "Bearer"
            };
            _authServiceMock.Setup(s => s.RefreshTokenAsync(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<RefreshTokenResponse>.Success(response));

            // Act
            var result = await _authController.RefreshToken(request, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var resultValue = Assert.IsType<RefreshTokenResponse>(okResult.Value);
            Assert.Equal(response, resultValue);
        }

        [Fact]
        public async Task ChangePassword_WithValidRequest_ReturnsNoContent()
        {
            // Arrange
            var request = new ChangePasswordRequest
            {
                CurrentPassword = "old-password",
                NewPassword = "new-password",
                ConfirmNewPassword = "new-password"
            };
            var userId = Guid.NewGuid();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.ChangePasswordAsync(userId, request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            // Act
            var result = await _authController.ChangePassword(request, CancellationToken.None);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Register_WhenConflict_ReturnsConflict()
        {
            // Arrange
            var request = new RegisterUserRequest
            {
                Email = "existing@example.com",
                Password = "password123",
                ConfirmPassword = "password123",
                FirstName = "Existing",
                LastName = "User"
            };
            _authServiceMock.Setup(s => s.RegisterAsync(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<UserResponse>.Failure("A user with this email address already exists", "CONFLICT"));

            // Act
            var result = await _authController.Register(request, CancellationToken.None);

            // Assert
            // The API layer may return a framework ConflictObjectResult or a custom extended ConflictObjectResult.
            var conflictResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.True(conflictResult is ConflictObjectResult || conflictResult.GetType().Name.Contains("ConflictObjectResult"),
                $"Expected a conflict result type but got {conflictResult.GetType().FullName}");
            var conflictObj = conflictResult.Value;
            Assert.NotNull(conflictObj);
            var codeProp = conflictObj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(codeProp);
            Assert.Equal("CONFLICT", codeProp!.GetValue(conflictObj));
        }

        [Fact]
        public async Task RefreshToken_WhenInvalid_ReturnsUnauthorized()
        {
            // Arrange
            var request = new RefreshTokenRequest { RefreshToken = "invalid-token" };
            _authServiceMock.Setup(s => s.RefreshTokenAsync(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<RefreshTokenResponse>.Failure("Invalid or expired refresh token", "UNAUTHORIZED"));

            // Act
            var result = await _authController.RefreshToken(request, CancellationToken.None);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
            var obj = unauthorizedResult.Value;
            Assert.NotNull(obj);
            var codeProp = obj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(codeProp);
            Assert.Equal("UNAUTHORIZED", codeProp!.GetValue(obj));
        }

        [Fact]
        public async Task ChangePassword_WhenUserNotFound_ReturnsNotFound()
        {
            // Arrange
            var request = new ChangePasswordRequest
            {
                CurrentPassword = "old",
                NewPassword = "new12345",
                ConfirmNewPassword = "new12345"
            };
            var userId = Guid.NewGuid();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.ChangePasswordAsync(userId, request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure("User not found", "NOT_FOUND"));

            // Act
            var result = await _authController.ChangePassword(request, CancellationToken.None);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var obj = notFoundResult.Value;
            Assert.NotNull(obj);
            var codeProp = obj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(codeProp);
            Assert.Equal("NOT_FOUND", codeProp!.GetValue(obj));
        }

        [Fact]
        public async Task ChangePassword_WhenCurrentPasswordIncorrect_ReturnsUnauthorized()
        {
            // Arrange
            var request = new ChangePasswordRequest
            {
                CurrentPassword = "wrong",
                NewPassword = "new12345",
                ConfirmNewPassword = "new12345"
            };
            var userId = Guid.NewGuid();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.ChangePasswordAsync(userId, request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Failure("Current password is incorrect", "UNAUTHORIZED"));

            // Act
            var result = await _authController.ChangePassword(request, CancellationToken.None);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var obj = unauthorizedResult.Value;
            Assert.NotNull(obj);
            var codeProp = obj!.GetType().GetProperty("ErrorCode");
            Assert.NotNull(codeProp);
            Assert.Equal("UNAUTHORIZED", codeProp!.GetValue(obj));
        }

        [Fact]
        public async Task LogoutFromAllDevices_Success_ReturnsNoContent()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _authServiceMock.Setup(s => s.LogoutFromAllDevicesAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result.Success());

            // Act
            var result = await _authController.LogoutFromAllDevices(CancellationToken.None);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void GetCurrentUser_ReturnsOkWithUserInfo()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _currentUserContextMock.Setup(c => c.UserId).Returns(userId);
            _currentUserContextMock.Setup(c => c.Email).Returns("user@example.com");
            _currentUserContextMock.Setup(c => c.FirstName).Returns("First");
            _currentUserContextMock.Setup(c => c.LastName).Returns("Last");
            _currentUserContextMock.Setup(c => c.FullName).Returns("First Last");
            _currentUserContextMock.Setup(c => c.TenantId).Returns(Guid.NewGuid());
            _currentUserContextMock.Setup(c => c.HotelId).Returns((Guid?)null);
            _currentUserContextMock.Setup(c => c.Roles).Returns(new[] { "User", "Admin" });
            _currentUserContextMock.Setup(c => c.IsAuthenticated).Returns(true);

            // Act
            var result = _authController.GetCurrentUser();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var userInfo = okResult.Value;
            Assert.NotNull(userInfo);
            var userInfoType = userInfo!.GetType();
            Assert.Equal(userId, userInfoType.GetProperty("UserId")!.GetValue(userInfo));
            Assert.Equal("user@example.com", userInfoType.GetProperty("Email")!.GetValue(userInfo));
            Assert.True((bool)userInfoType.GetProperty("IsAuthenticated")!.GetValue(userInfo)!);
        }
    }
}
