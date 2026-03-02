using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public interface ICsvParser {
  IEnumerable<RawRecord> Parse(string filePath);
}
