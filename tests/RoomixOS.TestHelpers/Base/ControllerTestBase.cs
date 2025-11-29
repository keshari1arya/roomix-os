using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;

namespace RoomixOS.TestHelpers.Base;

/// <summary>
/// Base class for API controller unit tests with standardized setup.
/// Provides common mocks and helper methods for controller testing.
/// </summary>
/// <typeparam name="TController">The controller type being tested</typeparam>
public abstract class ControllerTestBase<TController> : BaseUnitTest
    where TController : ControllerBase
{
    protected readonly Mock<ICurrentUserContext> MockCurrentUserContext;
    protected new readonly Mock<ILogger<TController>> MockLogger;

    protected Guid TestTenantId { get; }
    protected Guid TestUserId { get; }

    protected ControllerTestBase()
    {
        // Initialize test IDs
        TestTenantId = Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452");
        TestUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");

        // Setup common mocks
        MockCurrentUserContext = new Mock<ICurrentUserContext>();
        MockLogger = new Mock<ILogger<TController>>();

        // Configure default mock behaviors
        SetupDefaultMocks();
    }

    /// <summary>
    /// Sets up default mock behaviors. Override to customize for specific test classes.
    /// </summary>
    protected virtual void SetupDefaultMocks()
    {
        MockCurrentUserContext.Setup(x => x.TenantId).Returns(TestTenantId);
        MockCurrentUserContext.Setup(x => x.UserId).Returns(TestUserId);
        MockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasRole(It.IsAny<string>())).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasAnyRole(It.IsAny<string[]>())).Returns(true);
    }

    /// <summary>
    /// Creates a controller instance with the specified dependencies.
    /// </summary>
    protected TController CreateController(params object[] dependencies)
    {
        var controller = (TController)Activator.CreateInstance(typeof(TController), dependencies)!;
        
        // Setup controller context
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        return controller;
    }

    /// <summary>
    /// Sets up the current user context with a specific tenant ID.
    /// </summary>
    protected void SetupTenantContext(Guid tenantId, Guid? userId = null)
    {
        MockCurrentUserContext.Setup(x => x.TenantId).Returns(tenantId);
        if (userId.HasValue)
        {
            MockCurrentUserContext.Setup(x => x.UserId).Returns(userId.Value);
        }
    }

    /// <summary>
    /// Sets up the current user context with specific role permissions.
    /// </summary>
    protected void SetupUserRoles(params string[] roles)
    {
        MockCurrentUserContext.Setup(x => x.HasRole(It.Is<string>(r => roles.Contains(r)))).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasAnyRole(It.Is<string[]>(r => r.Any(roles.Contains)))).Returns(true);
    }

    /// <summary>
    /// Asserts that the result is a successful response with the expected status code.
    /// </summary>
    protected void AssertSuccessResult<T>(ActionResult<T> result, int expectedStatusCode = 200)
    {
        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        
        if (expectedStatusCode == 200)
        {
            Assert.IsType<OkObjectResult>(result.Result);
        }
        else if (expectedStatusCode == 201)
        {
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }
    }

    /// <summary>
    /// Asserts that the result is a bad request response.
    /// </summary>
    protected void AssertBadRequestResult<T>(ActionResult<T> result)
    {
        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    /// <summary>
    /// Asserts that the result is a not found response.
    /// </summary>
    protected void AssertNotFoundResult<T>(ActionResult<T> result)
    {
        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    /// <summary>
    /// Asserts that the result is an unauthorized response.
    /// </summary>
    protected void AssertUnauthorizedResult<T>(ActionResult<T> result)
    {
        Assert.NotNull(result);
        Assert.NotNull(result.Result);
        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}

