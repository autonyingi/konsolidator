using FluentAssertions;
using Konsolidator.Core.Models;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class TransformationServiceTests {
  [Fact]
  public void Should_Split_RawContent_Into_Three_Segments() {
    // Arrange
    var service = new TransformationService();
    var rawRecord = new RawRecord {
      RawContent = "2025MSAHI0982615-GBLGP-AKMSAF0475",
      LineNumber = 1
    };

    // Act
    var result = service.Transform(rawRecord);

    // Assert
    result.HouseManifestNumber.Should().Be("2025MSAHI0982615");
    result.UnusedValue.Should().Be("GBLGP");
    result.HouseBillOfLadingNumber.Should().Be("AKMSAF0475");
  }

  [Theory]
  [InlineData("PART1-PART2")]
  [InlineData("PART1-PART2-PART3-PART4")]
  public void Should_Throw_When_Invalid_Format(string content) {
    // Arrange
    var service = new TransformationService();
    var rawRecord = new RawRecord {
      RawContent = content,
      LineNumber = 1
    };

    // Act
    Action act = () => service.Transform(rawRecord);

    // Assert
    act.Should().Throw<FormatException>();
  }
}
