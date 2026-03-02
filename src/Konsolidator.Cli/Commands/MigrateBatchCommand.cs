using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Konsolidator.Core.Models;
using Konsolidator.Core.Services;
using Microsoft.Extensions.Configuration;
using Serilog;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Konsolidator.Cli.Commands;

public class MigrateBatchCommand : AsyncCommand<MigrateBatchCommand.Settings> {
  private readonly IBatchFileService _batchFileService;
  private readonly ICsvParser _parser;
  private readonly ITransformationService _transformer;
  private readonly IDataService _dataService;
  private readonly IValidationService _validator;
  private readonly IApiService _apiService;
  private readonly IConfiguration _configuration;

  public MigrateBatchCommand(
      IBatchFileService batchFileService,
      ICsvParser parser,
      ITransformationService transformer,
      IDataService dataService,
      IValidationService validator,
      IApiService apiService,
      IConfiguration configuration) {
    _batchFileService = batchFileService;
    _parser = parser;
    _transformer = transformer;
    _dataService = dataService;
    _validator = validator;
    _apiService = apiService;
    _configuration = configuration;
  }

  public sealed class Settings : CommandSettings {
    [CommandArgument(0, "[DIRECTORY]")]
    [Description("The directory containing source CSV files. Defaults to current directory.")]
    public string? Directory { get; set; }

    [CommandOption("-p|--pattern")]
    [Description("The file search pattern.")]
    [DefaultValue("*.csv")]
    public string Pattern { get; set; } = "*.csv";

    [CommandOption("-d|--dry-run")]
    [Description("Perform a dry run without persisting or moving files.")]
    [DefaultValue(false)]
    public bool DryRun { get; set; }
  }

  public override async Task<int> ExecuteAsync([NotNull] CommandContext context, [NotNull] Settings settings, CancellationToken cancellationToken) {
    var dirPath = settings.Directory ?? System.IO.Directory.GetCurrentDirectory();
    var files = _batchFileService.GetPendingFiles(dirPath, settings.Pattern).ToList();

    if (!files.Any()) {
      AnsiConsole.MarkupLine($"[yellow]No files found matching pattern '{settings.Pattern}' in '{dirPath}'.[/]");
      return 0;
    }

    AnsiConsole.MarkupLine($"[blue]Found {files.Count} files to process.[/]");

    var processedBase = _configuration.GetValue<string>("Batch:ProcessedFolderPath") ?? "processed";
    var delayMs = _configuration.GetValue<int>("Batch:ApiCallDelayMs");

    var summary = new List<(string File, string Status, int Count, int Errors)>();

    foreach (var file in files) {
      var fileName = Path.GetFileName(file);
      AnsiConsole.Write(new Rule($"[yellow]Processing: {fileName}[/]"));
      
      try {
        var rawRecords = _parser.Parse(file).ToList();
        var transformedRecords = new List<TransformedRecord>();
        var errors = new List<string>();

        // Step 1: Transform
        AnsiConsole.Progress()
            .Start(ctx => {
              var task = ctx.AddTask($"[green]Transforming {fileName}[/]");
              task.MaxValue = rawRecords.Count;

              foreach (var raw in rawRecords) {
                try {
                  var transformed = _transformer.Transform(raw);
                  if (_validator.Validate(transformed, out var valErrors)) {
                    transformedRecords.Add(transformed);
                  } else {
                    errors.Add($"Line {raw.LineNumber}: {string.Join(", ", valErrors)}");
                  }
                } catch (Exception ex) {
                  errors.Add($"Line {raw.LineNumber}: {ex.Message}");
                }
                task.Increment(1);
              }
            });

        if (errors.Any()) {
          AnsiConsole.MarkupLine($"  [red]![/] {errors.Count} records failed validation/transformation.");
        }

        // Step 2: Upload
        if (!settings.DryRun && transformedRecords.Any()) {
          _dataService.InitializeDatabase();
          var jobId = _dataService.CreateJob(file);
          
          AnsiConsole.MarkupLine($"  [blue]i[/] Uploading {transformedRecords.Count} records...");
          var success = await _apiService.UploadAsync(transformedRecords, delayMs, cancellationToken);
          
          if (success) {
            _dataService.UpdateJobStatus(jobId, errors.Any() ? "CompletedWithErrors" : "Completed", transformedRecords.Count);
            _batchFileService.MoveToProcessed(file, processedBase);
            summary.Add((fileName, "Success", transformedRecords.Count, errors.Count));
          } else {
            _dataService.UpdateJobStatus(jobId, "Failed", transformedRecords.Count);
            summary.Add((fileName, "Failed (API)", transformedRecords.Count, errors.Count));
          }
        } else if (settings.DryRun) {
          summary.Add((fileName, "Dry Run", transformedRecords.Count, errors.Count));
        } else {
          summary.Add((fileName, "No Data", 0, errors.Count));
        }
      } catch (Exception ex) {
        AnsiConsole.MarkupLine($"[red]Error processing {file}: {ex.Message}[/]");
        Log.Error(ex, "Batch error for file {File}", file);
        summary.Add((fileName, "Error", 0, 0));
      }
    }

    // Output Summary Table
    var table = new Table().Border(TableBorder.Rounded);
    table.AddColumn("File");
    table.AddColumn("Status");
    table.AddColumn("Records", c => c.RightAligned());
    table.AddColumn("Issues", c => c.RightAligned());

    foreach (var item in summary) {
      var statusColor = item.Status == "Success" ? "green" : (item.Status == "Dry Run" ? "yellow" : "red");
      var issueColor = item.Errors > 0 ? "red" : "grey";
      table.AddRow(
          item.File, 
          $"[{statusColor}]{item.Status}[/]", 
          item.Count.ToString(),
          $"[{issueColor}]{item.Errors}[/]");
    }

    AnsiConsole.WriteLine();
    AnsiConsole.Write(new Rule("[blue]Batch Summary[/]"));
    AnsiConsole.Write(table);

    return 0;
  }
}
