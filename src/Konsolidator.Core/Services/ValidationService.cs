using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public interface IValidationService {
  bool Validate(TransformedRecord record, out string[] errors);
}

public class ValidationService : IValidationService {
  public bool Validate(TransformedRecord record, out string[] errors) {
    var errorList = new List<string>();

    if (string.IsNullOrWhiteSpace(record.HouseManifestNumber)) {
      errorList.Add($"{nameof(record.HouseManifestNumber)} is required.");
    }
    if (string.IsNullOrWhiteSpace(record.UnusedValue)) {
      errorList.Add($"{nameof(record.UnusedValue)} is required.");
    }
    if (string.IsNullOrWhiteSpace(record.HouseBillOfLadingNumber)) {
      errorList.Add($"{nameof(record.HouseBillOfLadingNumber)} is required.");
    }

    if (!string.IsNullOrWhiteSpace(record.HouseManifestNumber) && record.HouseManifestNumber.Length < 5) {
      errorList.Add($"{nameof(record.HouseManifestNumber)} must be at least 5 characters long.");
    }

    errors = errorList.ToArray();
    return !errorList.Any();
  }
}
