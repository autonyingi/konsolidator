using Konsolidator.Core.Services;
using Microsoft.Extensions.FileProviders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure binding URLs from config
var urls = builder.Configuration["Urls"];
if (!string.IsNullOrEmpty(urls)) {
    builder.WebHost.UseUrls(urls);
}

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Core Services
builder.Services.AddSingleton<ICsvParser, CsvParser>();
builder.Services.AddSingleton<IBatchFileService, BatchFileService>();
builder.Services.AddSingleton<ITransformationService, TransformationService>();
builder.Services.AddSingleton<IValidationService, ValidationService>();

// Configure Data and API Services
var dbPath = PathService.GetDatabasePath();
var dataService = new DataService($"Data Source={dbPath}");
dataService.InitializeDatabase();
builder.Services.AddSingleton<IDataService>(dataService);

#if DEBUG
var defaultEnv = "Development";
#else
var defaultEnv = "Production";
#endif
var apiEnv = defaultEnv;
var devUrl = builder.Configuration["Api:DevUrl"] ?? "http://localhost:9200/upsert";
var prodUrl = builder.Configuration["Api:ProdUrl"] ?? "";
builder.Services.AddSingleton<IApiService>(new ApiService(apiEnv, devUrl, prodUrl));

// Add CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// Prepare for SSG serving
app.UseDefaultFiles();
app.UseStaticFiles();

// SPA Fallback for Next.js
app.MapFallbackToFile("index.html");

app.UseAuthorization();
app.MapControllers();

var serverUrls = builder.Configuration["Urls"] ?? "http://localhost:5000";
Log.Information("Konsolidator Web API starting. Configured to listen on: {Urls}", serverUrls);

app.Run();
