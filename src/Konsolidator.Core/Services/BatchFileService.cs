namespace Konsolidator.Core.Services;

public interface IBatchFileService {
  IEnumerable<string> GetPendingFiles(string directoryPath, string pattern);
  string MoveToProcessed(string filePath, string baseProcessedPath);
}

public class BatchFileService : IBatchFileService {
  public IEnumerable<string> GetPendingFiles(string directoryPath, string pattern) {
    if (!Directory.Exists(directoryPath)) {
      return Enumerable.Empty<string>();
    }
    return Directory.GetFiles(directoryPath, pattern);
  }

  public string MoveToProcessed(string filePath, string baseProcessedPath) {
    if (!File.Exists(filePath)) {
      throw new FileNotFoundException("Source file not found", filePath);
    }

    var fileName = Path.GetFileName(filePath);
    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    var targetDir = Path.Combine(baseProcessedPath, timestamp);

    if (!Directory.Exists(targetDir)) {
      Directory.CreateDirectory(targetDir);
    }

    var targetPath = Path.Combine(targetDir, fileName);
    File.Move(filePath, targetPath);
    
    return targetPath;
  }
}
