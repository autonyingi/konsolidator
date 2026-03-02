using FluentAssertions;
using Konsolidator.Core.Services;
using Xunit;

namespace Konsolidator.Tests;

public class BatchFileServiceTests {
  [Fact]
  public void Should_Find_Files_Matching_Pattern() {
    // Arrange
    var service = new BatchFileService();
    var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    Directory.CreateDirectory(tempDir);
    File.WriteAllText(Path.Combine(tempDir, "test1.csv"), "content");
    File.WriteAllText(Path.Combine(tempDir, "test2.txt"), "content");

    try {
      // Act
      var files = service.GetPendingFiles(tempDir, "*.csv").ToList();

      // Assert
      files.Should().HaveCount(1);
      files[0].Should().Contain("test1.csv");
    } finally {
      Directory.Delete(tempDir, true);
    }
  }

  [Fact]
  public void Should_Move_File_To_Processed_Directory() {
    // Arrange
    var service = new BatchFileService();
    var sourceDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    var processedDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    Directory.CreateDirectory(sourceDir);
    Directory.CreateDirectory(processedDir);
    
    var sourceFile = Path.Combine(sourceDir, "to_process.csv");
    File.WriteAllText(sourceFile, "data");

    try {
      // Act
      var targetPath = service.MoveToProcessed(sourceFile, processedDir);

      // Assert
      File.Exists(sourceFile).Should().BeFalse();
      File.Exists(targetPath).Should().BeTrue();
      targetPath.Should().Contain(processedDir);
    } finally {
      if (Directory.Exists(sourceDir)) Directory.Delete(sourceDir, true);
      if (Directory.Exists(processedDir)) Directory.Delete(processedDir, true);
    }
  }
}
