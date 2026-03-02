using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface ICsvParser {
  IEnumerable<RawRecord> Parse(string filePath);
}
