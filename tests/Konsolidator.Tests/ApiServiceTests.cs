using FluentAssertions;
using Konsolidator.Core.Models;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class ApiServiceTests {
  [Fact]
  public async Task Should_Handle_Api_Call_Even_If_Offline() {
    // Arrange
    var service = new ApiService("Development", "http://localhost:9999/offline", "http://prod/upload");
    var records = new List<TransformedRecord> {
      new TransformedRecord { HouseManifestNumber = "M123", HouseBillOfLadingNumber = "B456" }
    };

    // Act
    // This will return false because localhost:9999 is not running
    var result = await service.UploadAsync(records, 0, CancellationToken.None);

    // Assert
    result.Should().BeFalse();
  }

  [Fact]
  public async Task Should_Respect_Delay_Between_Calls() {
    // Arrange
    var service = new ApiService("Production", "http://localhost:9200/upsert", "http://prod/upload");
    var records = new List<TransformedRecord> {
      new TransformedRecord { HouseManifestNumber = "M1", HouseBillOfLadingNumber = "B1" },
      new TransformedRecord { HouseManifestNumber = "M2", HouseBillOfLadingNumber = "B2" }
    };
    var delayMs = 100;
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    // Act
    // Production mode currently just simulates delay + logs, so it should return true
    var result = await service.UploadAsync(records, delayMs, CancellationToken.None);
    stopwatch.Stop();

    // Assert
    result.Should().BeTrue();
    stopwatch.ElapsedMilliseconds.Should().BeGreaterThanOrEqualTo(delayMs * records.Count);
  }
}
