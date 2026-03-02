using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Konsolidator.Tests;

public class ConfigurationTests {
  [Fact]
  public void Should_Load_Api_Settings_From_Configuration() {
    // Arrange
    var json = @"{
      ""Api"": {
        ""Endpoint"": ""https://api.example.com/v1"",
        ""ApiKey"": ""test-api-key""
      }
    }";
    var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
    var config = new ConfigurationBuilder()
        .AddJsonStream(stream)
        .Build();

    // Act
    var endpoint = config["Api:Endpoint"];
    var apiKey = config["Api:ApiKey"];

    // Assert
    endpoint.Should().Be("https://api.example.com/v1");
    apiKey.Should().Be("test-api-key");
  }

  [Fact]
  public void Should_Load_Transformation_Rules_From_Configuration() {
    // Arrange
    var json = @"{
      ""Transformation"": {
        ""Delimiter"": ""-"",
        ""ExpectedSegments"": 3
      }
    }";
    var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
    var config = new ConfigurationBuilder()
        .AddJsonStream(stream)
        .Build();

    // Act
    var delimiter = config["Transformation:Delimiter"];
    var expectedSegments = int.Parse(config["Transformation:ExpectedSegments"] ?? "0");

    // Assert
    delimiter.Should().Be("-");
    expectedSegments.Should().Be(3);
  }
}
