using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface ITransformationService {
  TransformedRecord Transform(RawRecord rawRecord);
}
