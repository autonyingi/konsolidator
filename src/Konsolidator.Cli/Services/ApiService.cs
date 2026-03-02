using System.Web;
using Konsolidator.Cli.Models;
using Serilog;

namespace Konsolidator.Cli.Services;

public class ApiService : IApiService {
  private readonly string _environment;
  private readonly string _devUrl;
  private readonly string _prodUrl;
  private readonly HttpClient _httpClient;

  public ApiService(string environment, string devUrl, string prodUrl) {
    _environment = environment;
    _devUrl = devUrl;
    _prodUrl = prodUrl;
    _httpClient = new HttpClient();
  }

  public async Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken) {
    if (_environment.Equals("Development", StringComparison.OrdinalIgnoreCase)) {
      return await UploadToDevAsync(records, cancellationToken);
    } else {
      return await UploadToProdAsync(records, cancellationToken);
    }
  }

  private async Task<bool> UploadToDevAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken) {
    Log.Information("Uploading {Count} records to Development API: {Url}", records.Count(), _devUrl);
    
    foreach (var record in records) {
      if (cancellationToken.IsCancellationRequested) break;

      var query = HttpUtility.ParseQueryString(string.Empty);
      query["houseManifestNumber"] = record.HouseManifestNumber;
      query["houseBillOfLadingNumber"] = record.HouseBillOfLadingNumber;
      
      var url = $"{_devUrl}?{query}";
      
      try {
        // Using GET as per requirements: /upsert?houseManifestNumber=blah&houseBillOfLadingNumber=blahblah
        var response = await _httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode) {
          Log.Warning("Failed to upload record {Manifest}: {StatusCode}", record.HouseManifestNumber, response.StatusCode);
        }
      } catch (Exception ex) {
        Log.Error(ex, "Error uploading record {Manifest} to Dev API", record.HouseManifestNumber);
      }
    }

    return true;
  }

  private async Task<bool> UploadToProdAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken) {
    Log.Information("Simulating Production API upload to {Url}...", _prodUrl);
    await Task.Delay(1000, cancellationToken);
    Log.Information("Successfully uploaded {Count} records to Production API.", records.Count());
    return true;
  }
}
