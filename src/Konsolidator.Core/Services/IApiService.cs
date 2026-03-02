using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public interface IApiService {
  Task<bool> UploadAsync(IEnumerable<TransformedRecord> records, int delayMs, CancellationToken cancellationToken);
}
