using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface IApiService {
  Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, int delayMs, CancellationToken cancellationToken);
}
