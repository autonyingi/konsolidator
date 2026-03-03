using FluentAssertions;
using Konsolidator.Core.Models;
using Konsolidator.Core.Services;
using Konsolidator.Web.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Konsolidator.Tests;

public class MigrationControllerTests {
  private readonly Mock<IBatchFileService> _batchFileServiceMock = new();
  private readonly Mock<ICsvParser> _parserMock = new();
  private readonly Mock<ITransformationService> _transformerMock = new();
  private readonly Mock<IValidationService> _validatorMock = new();
  private readonly Mock<IApiService> _apiServiceMock = new();
  private readonly Mock<IDataService> _dataServiceMock = new();
  private readonly Mock<IConfiguration> _configurationMock = new();
  private readonly MigrationController _controller;

  public MigrationControllerTests() {
    _controller = new MigrationController(
        _batchFileServiceMock.Object,
        _parserMock.Object,
        _transformerMock.Object,
        _validatorMock.Object,
        _apiServiceMock.Object,
        _dataServiceMock.Object,
        _configurationMock.Object);
  }

  [Fact]
  public async Task ProcessSingle_ShouldReturnOk_WhenRecordIsValidAndUploadSucceeds() {
    // Arrange
    var request = new SingleRecordRequest {
      HouseManifestNumber = "2025MSAHI0982615",
      HouseBillOfLadingNumber = "AKMSAF0475"
    };

    _validatorMock.Setup(v => v.Validate(It.IsAny<TransformedRecord>(), out It.Ref<string[]>.IsAny))
        .Returns(true);
    _apiServiceMock.Setup(a => a.UploadAsync(It.IsAny<IEnumerable<TransformedRecord>>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(true);

    // Act
    // ProcessSingle does not exist yet, so this will fail to compile.
    // In TDD "Red" phase, we want it to fail.
    var result = await _controller.ProcessSingle(request);

    // Assert
    result.Should().BeOfType<OkObjectResult>();
  }

  [Fact]
  public async Task ProcessSingle_ShouldReturnBadRequest_WhenValidationFails() {
    // Arrange
    var request = new SingleRecordRequest {
      HouseManifestNumber = "short",
      HouseBillOfLadingNumber = "valid"
    };

    string[] errors = ["HouseManifestNumber must be at least 5 characters long."];
    _validatorMock.Setup(v => v.Validate(It.IsAny<TransformedRecord>(), out errors))
        .Returns(false);

    // Act
    var result = await _controller.ProcessSingle(request);

    // Assert
    result.Should().BeOfType<BadRequestObjectResult>();
  }
}

public class SingleRecordRequest {
  public string HouseManifestNumber { get; set; } = string.Empty;
  public string HouseBillOfLadingNumber { get; set; } = string.Empty;
}
