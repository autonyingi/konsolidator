using Konsolidator.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Konsolidator.Web.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MigrationController : ControllerBase {
  private readonly IBatchFileService _batchFileService;
  private readonly ICsvParser _parser;
  private readonly ITransformationService _transformer;
  private readonly IValidationService _validator;
  private readonly IApiService _apiService;
  private readonly IDataService _dataService;
  private readonly IConfiguration _configuration;

  public MigrationController(
      IBatchFileService batchFileService,
      ICsvParser parser,
      ITransformationService transformer,
      IValidationService validator,
      IApiService apiService,
      IDataService dataService,
      IConfiguration configuration) {
    _batchFileService = batchFileService;
    _parser = parser;
    _transformer = transformer;
    _validator = validator;
    _apiService = apiService;
    _dataService = dataService;
    _configuration = configuration;
  }

  [HttpPost("execute")]
  public async Task<IActionResult> ExecuteMigration([FromBody] MigrationRequest request) {
    if (string.IsNullOrWhiteSpace(request.DirectoryPath)) {
      return BadRequest("Directory path is required.");
    }

    var files = _batchFileService.GetPendingFiles(request.DirectoryPath, request.Pattern ?? "*.csv").ToList();
    if (!files.Any()) {
      return NotFound("No files matching the pattern were found.");
    }

    // Run migration in background (fire and forget for this simple version, or use a job queue)
    _ = Task.Run(async () => {
      var processedBase = _configuration.GetValue<string>("Batch:ProcessedFolderPath") ?? "processed";
      var delayMs = _configuration.GetValue<int>("Batch:ApiCallDelayMs");

      foreach (var file in files) {
        try {
          var rawRecords = _parser.Parse(file).ToList();
          var transformedRecords = new List<Core.Models.TransformedRecord>();

          foreach (var raw in rawRecords) {
            var transformed = _transformer.Transform(raw);
            if (_validator.Validate(transformed, out _)) {
              transformedRecords.Add(transformed);
            }
          }

          if (transformedRecords.Any()) {
            _dataService.InitializeDatabase();
            var jobId = _dataService.CreateJob(file);
            var success = await _apiService.UploadAsync(transformedRecords, delayMs, CancellationToken.None);
            
            if (success) {
              _dataService.UpdateJobStatus(jobId, "Completed", transformedRecords.Count);
              _batchFileService.MoveToProcessed(file, processedBase);
            } else {
              _dataService.UpdateJobStatus(jobId, "Failed", transformedRecords.Count);
            }
          }
        } catch (Exception ex) {
          Serilog.Log.Error(ex, "API Batch error for file {File}", file);
        }
      }
    });

    return Ok(new { Message = $"Migration started for {files.Count} files.", FileCount = files.Count });
  }
}

public class MigrationRequest {
  public string DirectoryPath { get; set; } = string.Empty;
  public string? Pattern { get; set; }
}
