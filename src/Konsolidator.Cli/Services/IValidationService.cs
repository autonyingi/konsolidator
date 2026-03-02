using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface IValidationService {
  bool Validate(TransformedRecord record, out string[] errors);
}
