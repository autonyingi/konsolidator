using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public class TransformationService : ITransformationService {

  private string ToAlphanumeric(string input)
  {
    if (string.IsNullOrEmpty(input))
      return string.Empty;

    return new string(input.Where(char.IsLetterOrDigit).ToArray());
  }
  public TransformedRecord Transform(RawRecord rawRecord) {
    if (string.IsNullOrWhiteSpace(rawRecord.RawContent)) {
      throw new ArgumentException("Raw content cannot be empty", nameof(rawRecord));
    }

    var segments = rawRecord.RawContent.Split(Constants.RecordDelimiter);

    if (segments.Length != Constants.ExpectedRecordSegments) {
      throw new FormatException($"Invalid record format at line {rawRecord.LineNumber}. Expected {Constants.ExpectedRecordSegments} segments separated by '{Constants.RecordDelimiter}', but found {segments.Length}. Content: {rawRecord.RawContent}");
    }

    return new TransformedRecord {
      HouseManifestNumber = ToAlphanumeric(segments[0].Trim()),
      UnusedValue = ToAlphanumeric(segments[1].Trim()),
      HouseBillOfLadingNumber = ToAlphanumeric(segments[2].Trim())
    };
  }
}
