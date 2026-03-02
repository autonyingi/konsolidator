using FluentAssertions;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class CsvParserTests {
  [Fact]
  public void Should_Concatenate_Split_Lines_Correctly() {
    // Arrange
    var parser = new CsvParser();
    var tempFile = Path.GetTempFileName();
    var content = new[] {
      "2025MSAHI0982615-",
      "GBLGP-AKMSAF0476",
      "\"2025MSAHI004831C-JPHKT-AKLMSA07309\"",
      "2025MSAHI0037137-",
      "GBLGP-AKMSAF0654"
    };
    File.WriteAllLines(tempFile, content);

    try {
      // Act
      var results = parser.Parse(tempFile).ToList();

      // Assert
      results.Should().HaveCount(3);
      results[0].RawContent.Should().Be("2025MSAHI0982615-GBLGP-AKMSAF0476");
      results[1].RawContent.Should().Be("2025MSAHI004831C-JPHKT-AKLMSA07309");
      results[2].RawContent.Should().Be("2025MSAHI0037137-GBLGP-AKMSAF0654");
    } finally {
      File.Delete(tempFile);
    }
  }
}
