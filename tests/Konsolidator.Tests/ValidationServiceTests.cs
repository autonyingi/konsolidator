using FluentAssertions;
using Konsolidator.Core.Models;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class ValidationServiceTests {
  [Fact]
  public void Should_Return_Errors_When_Fields_Are_Missing() {
    // Arrange
    var service = new ValidationService();
    var record = new TransformedRecord {
      HouseManifestNumber = "",
      UnusedValue = "VAL",
      HouseBillOfLadingNumber = ""
    };

    // Act
    var isValid = service.Validate(record, out var errors);

    // Assert
    isValid.Should().BeFalse();
    errors.Should().Contain("HouseManifestNumber is required.");
    errors.Should().Contain("HouseBillOfLadingNumber is required.");
  }

  [Fact]
  public void Should_Return_Error_When_ManifestNumber_Is_Too_Short() {
    // Arrange
    var service = new ValidationService();
    var record = new TransformedRecord {
      HouseManifestNumber = "123",
      UnusedValue = "VAL",
      HouseBillOfLadingNumber = "BL123"
    };

    // Act
    var isValid = service.Validate(record, out var errors);

    // Assert
    isValid.Should().BeFalse();
    errors.Should().Contain("HouseManifestNumber must be at least 5 characters long.");
  }
}
