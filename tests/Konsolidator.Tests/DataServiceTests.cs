using FluentAssertions;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class DataServiceTests {
  [Fact]
  public void Should_Initialize_Database_And_Perform_Job_Operations() {
    // Arrange
    var dbName = $"test_{Guid.NewGuid()}.db";
    var connectionString = $"Data Source={dbName}";
    var service = new DataService(connectionString);

    try {
      // Act
      service.InitializeDatabase();
      var jobId = service.CreateJob("test_source.csv");
      service.UpdateJobStatus(jobId, "Completed", 100);
      var jobs = service.GetJobs().ToList();

      // Assert
      jobId.Should().BeGreaterThan(0);
      jobs.Should().HaveCount(1);
      jobs[0].SourceFile.Should().Be("test_source.csv");
      jobs[0].Status.Should().Be("Completed");
      jobs[0].TotalRecords.Should().Be(100);
    } finally {
      Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
      if (File.Exists(dbName)) {
        File.Delete(dbName);
      }
    }
  }
}
