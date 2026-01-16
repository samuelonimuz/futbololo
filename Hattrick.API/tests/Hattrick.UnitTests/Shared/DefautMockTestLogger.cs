using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockTestLogger<T> : ILogger<T>
{
    public List<string> LoggedMessages { get; } = new List<string>();
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        LoggedMessages.Add(formatter(state, exception));
    }
}