using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Konsolidator.Cli.Services;
using Microsoft.Extensions.Configuration;
using Serilog;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Konsolidator.Cli.Commands;

public class MigrateCommand : AsyncCommand<MigrateCommand.Settings> {
  private readonly ICsvParser _parser;
  private readonly ITransformationService _transformer;
  private readonly IDataService _dataService;
  private readonly IValidationService _validator;
  private readonly IApiService _apiService;
  private readonly IConfiguration _configuration;

  public MigrateCommand(ICsvParser parser, ITransformationService transformer, IDataService dataService, IValidationService validator, IApiService apiService, IConfiguration configuration) {
    _parser = parser;
    _transformer = transformer;
    _dataService = dataService;
    _validator = validator;
    _apiService = apiService;
    _configuration = configuration;
  }

  public sealed class Settings : CommandSettings {
    [CommandArgument(0, "<SOURCE_FILE>")]
    [Description("The source CSV file to migrate.")]
    public string SourceFile { get; set; } = string.Empty;

    [CommandOption("-d|--dry-run")]
    [Description("Perform a dry run without persisting to database or uploading.")]
    [DefaultValue(false)]
    public bool DryRun { get; set; }

    [CommandOption("-o|--output-csv")]
    [Description("Path to save the intermediary structured CSV.")]
    public string? OutputCsv { get; set; }
  }

  public override Task<int> ExecuteAsync([NotNull] CommandContext context, [NotNull] Settings settings, CancellationToken cancellationToken) {
    if (!File.Exists(settings.SourceFile)) {
      AnsiConsole.MarkupLine($"[red]Error:[/] Source file '{settings.SourceFile}' not found.");
      return Task.FromResult(1);
    }

    int jobId = 0;
    if (!settings.DryRun) {
      AnsiConsole.Status().Start("Initializing database...", ctx => {
        _dataService.InitializeDatabase();
        jobId = _dataService.CreateJob(settings.SourceFile);
      });
    }

    var rawRecords = _parser.Parse(settings.SourceFile).ToList();
    var transformedRecords = new List<Models.TransformedRecord>();
    var errors = new List<string>();

    AnsiConsole.MarkupLine($"[blue]Info:[/] Found {rawRecords.Count} records to process.");

    AnsiConsole.Progress()
        .Start(progressCtx => {
          var task = progressCtx.AddTask("[green]Transforming[/]");
          task.MaxValue = rawRecords.Count;

          foreach (var raw in rawRecords) {
            try {
              var transformed = _transformer.Transform(raw);
              if (_validator.Validate(transformed, out var validationErrors)) {
                transformedRecords.Add(transformed);
              } else {
                errors.Add($"Line {raw.LineNumber}: {string.Join(", ", validationErrors)}");
                Log.Warning("Validation error at line {LineNumber}: {Errors}", raw.LineNumber, string.Join("; ", validationErrors));
              }
            } catch (Exception ex) {
              errors.Add($"Line {raw.LineNumber}: {ex.Message}");
              Log.Warning(ex, "Transformation error at line {LineNumber}", raw.LineNumber);
            }
            task.Increment(1);
          }
        });

    if (errors.Any()) {
      AnsiConsole.MarkupLine($"[yellow]Warning:[/] {errors.Count} records failed transformation.");
      foreach (var error in errors.Take(5)) {
        AnsiConsole.MarkupLine($"  [red]- {error}[/]");
      }
      if (errors.Count > 5) AnsiConsole.MarkupLine("  [grey]... and more[/]");
    }

    if (settings.OutputCsv != null) {
      SaveToCsv(transformedRecords, settings.OutputCsv);
      AnsiConsole.MarkupLine($"[green]Success:[/] Intermediary CSV saved to '{settings.OutputCsv}'.");
    }

    if (!settings.DryRun) {
      var delayMs = _configuration.GetValue<int>("Batch:ApiCallDelayMs");
      AnsiConsole.Status().Start("Uploading to API...", ctx => {
        _apiService.UploadAsync(transformedRecords, delayMs, cancellationToken).GetAwaiter().GetResult();
      });
      _dataService.UpdateJobStatus(jobId, errors.Any() ? "CompletedWithErrors" : "Completed", transformedRecords.Count);
      AnsiConsole.MarkupLine($"[green]Success:[/] Migration job #{jobId} completed.");
    } else {
      AnsiConsole.MarkupLine("[yellow]Dry run complete.[/] No changes were made.");
    }

    return Task.FromResult(0);
  }

  private void SaveToCsv(IEnumerable<Models.TransformedRecord> records, string path) {
    using var writer = new StreamWriter(path);
    writer.WriteLine($"\"{nameof(Models.TransformedRecord.HouseManifestNumber)}\",\"{nameof(Models.TransformedRecord.UnusedValue)}\",\"{nameof(Models.TransformedRecord.HouseBillOfLadingNumber)}\"");
    foreach (var record in records) {
      writer.WriteLine($"\"{record.HouseManifestNumber}\",\"{record.UnusedValue}\",\"{record.HouseBillOfLadingNumber}\"");
    }
  }
}
