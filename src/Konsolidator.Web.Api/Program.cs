using Konsolidator.Core.Services;
using Microsoft.Extensions.FileProviders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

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
var dbPath = Path.Combine(AppContext.BaseDirectory, "konsolidator.db");
builder.Services.AddSingleton<IDataService>(new DataService($"Data Source={dbPath}"));

#if DEBUG
var defaultEnv = "Development";
#else
var defaultEnv = "Production";
#endif
var apiEnv = builder.Configuration["Api:Environment"] ?? defaultEnv;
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

app.Run();
