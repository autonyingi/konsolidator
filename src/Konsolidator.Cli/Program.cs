using Konsolidator.Cli.Commands;
using Konsolidator.Cli.Infrastructure;
using Konsolidator.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Konsolidator.Cli;

public class Program {
  public static int Main(string[] args) {
    // args = ["migrate-batch",@"E:\New folder (2)\src\Konsolidator.Cli\poc/target/"];
    var configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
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
      
      var services = new ServiceCollection();
      services.AddSingleton<IConfiguration>(configuration);
      services.AddSingleton<ICsvParser, CsvParser>();
      services.AddSingleton<IBatchFileService, BatchFileService>();
      services.AddSingleton<ITransformationService, TransformationService>();
      services.AddSingleton<IValidationService, ValidationService>();
      
#if DEBUG
      var defaultEnv = "Development";
#else
      var defaultEnv = "Production";
#endif
      var apiEnv = configuration["Api:Environment"] ?? defaultEnv;
      var devUrl = configuration["Api:DevUrl"] ?? "http://localhost:9200/upsert";
      var prodUrl = configuration["Api:ProdUrl"] ?? "";
      
      services.AddSingleton<IApiService>(new ApiService(apiEnv, devUrl, prodUrl));
      
      var dbPath = PathService.GetDatabasePath();
      var dataService = new DataService($"Data Source={dbPath}");
      dataService.InitializeDatabase();
      services.AddSingleton<IDataService>(dataService);

      var registrar = new TypeRegistrar(services);
      var app = new CommandApp(registrar);
      
      app.Configure(config => {
        config.AddCommand<MigrateCommand>("migrate")
              .WithDescription("Migrate data from a single source file.");
        config.AddCommand<MigrateBatchCommand>("migrate-batch")
              .WithDescription("Migrate data from all matching files in a directory.");
      });

      return app.Run(args);
    } catch (Exception ex) {
      Log.Fatal(ex, "An unhandled exception occurred during application startup.");
      AnsiConsole.WriteException(ex);
      return 1;
    } finally {
      Log.CloseAndFlush();
    }
  }
}
