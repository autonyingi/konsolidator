using Serilog;
using Serilog.Events;
using Serilog.Sinks.InMemory;
using Xunit;
using FluentAssertions;

namespace Konsolidator.Tests;

public class LoggingTests {
  [Fact]
  public void Should_Log_Message_To_InMemory_Sink() {
    // Arrange
    Log.Logger = new LoggerConfiguration()
        .WriteTo.InMemory()
        .CreateLogger();

    // Act
    Log.Information("Test log message");

    // Assert
    InMemorySink.Instance.LogEvents
        .Should().Contain(e => e.MessageTemplate.Text == "Test log message" && e.Level == LogEventLevel.Information);
  }
}
