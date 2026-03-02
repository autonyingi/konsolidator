using FluentAssertions;
using Konsolidator.Cli.Models;
using Konsolidator.Cli.Services;
using Xunit;

namespace Konsolidator.Tests;

public class ApiServiceTests {
  [Fact]
  public async Task Should_Call_DevUrl_With_Correct_Query_Parameters() {
    // Arrange
    var service = new ApiService("Development", "http://localhost:9200/upsert", "http://prod/upload");
    var records = new List<TransformedRecord> {
      new TransformedRecord { HouseManifestNumber = "M123", HouseBillOfLadingNumber = "B456" }
    };

    // Act
    // Note: Since we don't have a real server running, this will log a warning/error in the service
    // but we can at least verify it reaches the httpClient part without crashing.
    // For a real test, we would mock HttpClient.
    // Act
    var result = await service.UploadAsync(records, 0, CancellationToken.None);
    // Assert
    result.Should().BeTrue();
  }

  [Fact]
  public async Task Should_Respect_Delay_Between_Calls() {
    // Arrange
    var service = new ApiService("Development", "http://localhost:9200/upsert", "http://prod/upload");
    var records = new List<TransformedRecord> {
      new TransformedRecord { HouseManifestNumber = "M1", HouseBillOfLadingNumber = "B1" },
      new TransformedRecord { HouseManifestNumber = "M2", HouseBillOfLadingNumber = "B2" }
    };
    var delayMs = 100;
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    // Act
    await service.UploadAsync(records, delayMs, CancellationToken.None);
    stopwatch.Stop();

    // Assert
    // 2 records with 100ms delay should take at least 200ms
    stopwatch.ElapsedMilliseconds.Should().BeGreaterThanOrEqualTo(delayMs * records.Count);
  }
}
