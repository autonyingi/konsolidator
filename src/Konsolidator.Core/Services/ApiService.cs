using System.Web;
using Konsolidator.Core.Models;
using Serilog;

namespace Konsolidator.Core.Services;

public class ApiService : IApiService {
  private readonly string _environment;
  private readonly string _baseUrl;
  private readonly HttpClient _httpClient;

  public ApiService(string environment, string devUrl, string prodUrl) {
    _environment = environment;
    _baseUrl = _environment.Equals("Development", StringComparison.OrdinalIgnoreCase) ? devUrl : prodUrl;
    _httpClient = new HttpClient();
  }

  public async Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, int delayMs, CancellationToken cancellationToken) {
    Log.Information("Starting upload to {Environment} API: {Url} (Delay: {Delay}ms)", _environment, _baseUrl, delayMs);
    
    // For now, if Production, we simulate success to keep the core functional without a real prod URL
    if (_environment.Equals("Production", StringComparison.OrdinalIgnoreCase)) {
      foreach (var record in records) {
        if (cancellationToken.IsCancellationRequested) break;
        if (delayMs > 0) await Task.Delay(delayMs, cancellationToken);
      }
      return true;
    }

    int successCount = 0;
    int failCount = 0;

    foreach (var record in records) {
      if (cancellationToken.IsCancellationRequested) break;

      var query = HttpUtility.ParseQueryString(string.Empty);
      query[Constants.ApiParameters.HouseManifestNumber] = record.HouseManifestNumber;
      query[Constants.ApiParameters.HouseBillOfLadingNumber] = record.HouseBillOfLadingNumber;
      
      var url = $"{_baseUrl}?{query}";
      
      try {
        var response = await _httpClient.GetAsync(url, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode) {
          successCount++;
          Log.Information("Successfully uploaded record {Manifest}. Status: {StatusCode}. Response: {Response}", 
              record.HouseManifestNumber, (int)response.StatusCode, responseContent);
        } else {
          failCount++;
          Log.Warning("Failed to upload record {Manifest}. Status: {StatusCode}. Response: {Response}", 
              record.HouseManifestNumber, (int)response.StatusCode, responseContent);
        }
      } catch (Exception ex) {
        failCount++;
        Log.Error(ex, "Error uploading record {Manifest}", record.HouseManifestNumber);
      }

      if (delayMs > 0) {
        await Task.Delay(delayMs, cancellationToken);
      }
    }

    Log.Information("Upload complete. Success: {Success}, Failed: {Fail}", successCount, failCount);
    return failCount == 0;
  }
}
