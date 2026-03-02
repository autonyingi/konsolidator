using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public class CsvParser : ICsvParser {
  public IEnumerable<RawRecord> Parse(string filePath) {
    if (!File.Exists(filePath)) {
      yield break;
    }

    var lines = File.ReadLines(filePath);
    var bufferedLine = string.Empty;
    var lineNumber = 0;

    foreach (var line in lines) {
      lineNumber++;
      var currentLine = line.Trim();
      
      if (string.IsNullOrWhiteSpace(currentLine)) {
        continue;
      }

      if (currentLine.EndsWith(Constants.RecordDelimiter)) {
        bufferedLine += currentLine;
        continue;
      }

      var fullContent = (bufferedLine + currentLine).Trim();
      
      // Remove surrounding quotes if present
      if (fullContent.StartsWith("\"") && fullContent.EndsWith("\"")) {
        fullContent = fullContent.Substring(1, fullContent.Length - 2);
      }

      yield return new RawRecord {
        RawContent = fullContent,
        LineNumber = lineNumber
      };

      bufferedLine = string.Empty;
    }
  }
}
