using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface IValidationService {
  bool Validate(TransformedRecord record, out string[] errors);
}

public class ValidationService : IValidationService {
  public bool Validate(TransformedRecord record, out string[] errors) {
    var errorList = new List<string>();

    if (string.IsNullOrWhiteSpace(record.HouseManifestNumber)) {
      errorList.Add("HouseManifestNumber is required.");
    }
    if (string.IsNullOrWhiteSpace(record.UnusedValue)) {
      errorList.Add("UnusedValue is required.");
    }
    if (string.IsNullOrWhiteSpace(record.HouseBillOfLadingNumber)) {
      errorList.Add("HouseBillOfLadingNumber is required.");
    }

    // Example format validation
    if (!string.IsNullOrWhiteSpace(record.HouseManifestNumber) && record.HouseManifestNumber.Length < 5) {
      errorList.Add("HouseManifestNumber must be at least 5 characters long.");
    }

    errors = errorList.ToArray();
    return !errorList.Any();
  }
}
