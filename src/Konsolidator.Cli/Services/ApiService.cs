using Konsolidator.Cli.Models;
using Serilog;

namespace Konsolidator.Cli.Services;

public interface IApiService {
  Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken);
}

public class ApiService : IApiService {
  public async Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, CancellationToken cancellationToken) {
    Log.Information("Simulating API upload of {Count} records...", records.Count());
    
    // Simulate network delay
    await Task.Delay(1000, cancellationToken);
    
    Log.Information("Successfully uploaded {Count} records to API.", records.Count());
    return true;
  }
}
