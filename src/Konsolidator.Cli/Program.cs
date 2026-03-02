using Microsoft.Extensions.Configuration;
using Serilog;
using Spectre.Console;

namespace Konsolidator.Cli;

public class Program {
  public static int Main(string[] args) {
    var configuration = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();

    var logFilePath = configuration["Logging:FilePath"] ?? "logs/konsolidator-.log";
    
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(configuration)
        .WriteTo.Console()
        .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
        .CreateLogger();

    try {
      AnsiConsole.Write(new FigletText("Konsolidator").Centered().Color(Color.Green));
      Log.Information("Konsolidator CLI starting...");
      
      // Future CLI initialization here...

      return 0;
    } catch (Exception ex) {
      Log.Fatal(ex, "An unhandled exception occurred during application startup.");
      return 1;
    } finally {
      Log.CloseAndFlush();
    }
  }
}
