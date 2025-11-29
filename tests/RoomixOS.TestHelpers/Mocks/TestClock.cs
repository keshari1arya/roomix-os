namespace RoomixOS.TestHelpers.Mocks;

/// <summary>
/// Controllable clock for testing time-dependent logic
/// </summary>
public sealed class TestClock
{
    private DateTime _currentTime;
    
    public TestClock()
    {
        _currentTime = new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
    }
    
    public DateTime UtcNow => _currentTime;
    public DateTime Now => _currentTime.ToLocalTime();
    public DateOnly Today => DateOnly.FromDateTime(_currentTime);
    public TimeOnly TimeOfDay => TimeOnly.FromDateTime(_currentTime);
    
    /// <summary>
    /// Sets the current time to a specific date/time
    /// </summary>
    public void SetTime(DateTime dateTime)
    {
        _currentTime = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
    }
    
    /// <summary>
    /// Advances the current time by the specified timespan
    /// </summary>
    public void Advance(TimeSpan timespan)
    {
        _currentTime = _currentTime.Add(timespan);
    }
    
    /// <summary>
    /// Advances the time by the specified number of days
    /// </summary>
    public void AdvanceDays(int days)
    {
        Advance(TimeSpan.FromDays(days));
    }
    
    /// <summary>
    /// Advances the time by the specified number of hours
    /// </summary>
    public void AdvanceHours(int hours)
    {
        Advance(TimeSpan.FromHours(hours));
    }
    
    /// <summary>
    /// Advances the time by the specified number of minutes
    /// </summary>
    public void AdvanceMinutes(int minutes)
    {
        Advance(TimeSpan.FromMinutes(minutes));
    }
    
    /// <summary>
    /// Resets the clock to the default time
    /// </summary>
    public void Reset()
    {
        _currentTime = new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
    }
}
