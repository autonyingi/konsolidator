using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public interface ITransformationService {
  TransformedRecord Transform(RawRecord rawRecord);
}
