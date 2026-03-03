using FluentAssertions;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class PathServiceTests {
  [Fact]
  public void GetDatabasePath_ShouldReturnPathInLocalAppData() {
    // Arrange
    var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    var expectedBase = Path.Combine(localAppData, "Konsolidator");
    var expectedPath = Path.Combine(expectedBase, "konsolidator.db");

    // Act
    // PathService doesn't exist yet, so this will fail to compile (Red phase)
    var actualPath = PathService.GetDatabasePath();

    // Assert
    actualPath.Should().Be(expectedPath);
  }

  [Fact]
  public void GetDatabasePath_ShouldCreateDirectory_IfItDoesNotExist() {
    // Arrange
    var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    var baseDir = Path.Combine(localAppData, "Konsolidator");
    
    if (Directory.Exists(baseDir)) {
      Directory.Delete(baseDir, true);
    }

    // Act
    PathService.GetDatabasePath();

    // Assert
    Directory.Exists(baseDir).Should().BeTrue();
  }
}
