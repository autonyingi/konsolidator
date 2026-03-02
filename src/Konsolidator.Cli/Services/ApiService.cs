using System.Web;
using Konsolidator.Cli.Models;
using Serilog;

namespace Konsolidator.Cli.Services;

public class ApiService : IApiService {
  private readonly string _environment;
  private readonly string _baseUrl;
  private readonly HttpClient _httpClient;

  public ApiService(string environment, string devUrl, string prodUrl) {
    _environment = environment;
    // Switch the base URL based on the detected environment
    _baseUrl = _environment.Equals("Development", StringComparison.OrdinalIgnoreCase) ? devUrl : prodUrl;
    _httpClient = new HttpClient();
  }

  public async Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken) {
    Log.Information("Starting upload to {Environment} API: {Url}", _environment, _baseUrl);
    
    int successCount = 0;
    int failCount = 0;

    foreach (var record in records) {
      if (cancellationToken.IsCancellationRequested) break;

      // Construct the URL with query parameters: /upsert?houseManifestNumber=blah&houseBillOfLadingNumber=blahblah
      var query = HttpUtility.ParseQueryString(string.Empty);
      query[Constants.ApiParameters.HouseManifestNumber] = record.HouseManifestNumber;
      query[Constants.ApiParameters.HouseBillOfLadingNumber] = record.HouseBillOfLadingNumber;
      
      var url = $"{_baseUrl}?{query}";
      
      try {
        var response = await _httpClient.GetAsync(url, cancellationToken);
        if (response.IsSuccessStatusCode) {
          successCount++;
        } else {
          failCount++;
          Log.Warning("Failed to upload record {Manifest}: {StatusCode}", record.HouseManifestNumber, response.StatusCode);
        }
      } catch (Exception ex) {
        failCount++;
        Log.Error(ex, "Error uploading record {Manifest}", record.HouseManifestNumber);
      }
    }

    Log.Information("Upload complete. Success: {Success}, Failed: {Fail}", successCount, failCount);
    return failCount == 0;
  }
}
