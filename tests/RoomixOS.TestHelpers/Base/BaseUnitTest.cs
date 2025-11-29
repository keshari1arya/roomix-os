using AutoFixture;
using Microsoft.Extensions.Logging;
using RoomixOS.TestHelpers.Mocks;

namespace RoomixOS.TestHelpers.Base;

/// <summary>
/// Base class for unit tests with common setup and utilities
/// </summary>
public abstract class BaseUnitTest : IDisposable
{
    protected readonly IFixture Fixture;
    protected readonly Mock<ILogger> MockLogger;
    protected readonly TestClock TestClock;
    
    protected BaseUnitTest()
    {
        // Setup AutoFixture for generating test data
        Fixture = new Fixture();
        Fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
            .ForEach(b => Fixture.Behaviors.Remove(b));
        Fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        
        // Setup common mocks
        MockLogger = new Mock<ILogger>();
        
        // Setup controllable test clock
        TestClock = new TestClock();
        
        // Configure fixture customizations
        ConfigureFixture();
    }
    
    /// <summary>
    /// Override to configure AutoFixture customizations for specific test classes
    /// </summary>
    protected virtual void ConfigureFixture()
    {
        // Default customizations can be added here
    }
    
    /// <summary>
    /// Creates a mock logger for the specified type
    /// </summary>
    protected Mock<ILogger<T>> CreateMockLogger<T>()
    {
        return new Mock<ILogger<T>>();
    }
    
    /// <summary>
    /// Sets up the test clock to return a specific date/time
    /// </summary>
    protected void SetTestTime(DateTime dateTime)
    {
        TestClock.SetTime(dateTime);
    }
    
    /// <summary>
    /// Advances the test clock by the specified timespan
    /// </summary>
    protected void AdvanceTime(TimeSpan timespan)
    {
        TestClock.Advance(timespan);
    }
    
    public virtual void Dispose()
    {
        // Cleanup resources if needed
        GC.SuppressFinalize(this);
    }
}
