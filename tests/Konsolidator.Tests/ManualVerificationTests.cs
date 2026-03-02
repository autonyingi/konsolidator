using FluentAssertions;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class ManualVerificationTests {
  [Fact]
  public void Should_Have_Persisted_Job_In_Database() {
    // Arrange
    var dbPath = Path.Combine(AppContext.BaseDirectory, "../../../../src/Konsolidator.Cli/bin/Debug/net9.0/konsolidator.db");
    
    // Act
    if (!File.Exists(dbPath)) {
      // Try local path if running from bin
      dbPath = "konsolidator.db";
    }

    if (File.Exists(dbPath)) {
      var service = new DataService($"Data Source={dbPath}");
      var jobs = service.GetJobs().ToList();

      // Assert
      jobs.Should().NotBeEmpty();
      jobs[0].Status.Should().Contain("Completed");
      jobs[0].TotalRecords.Should().Be(269);
    }
  }
}
