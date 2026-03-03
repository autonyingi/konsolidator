namespace Konsolidator.Core.Services;

public static class PathService {
  public static string GetDatabasePath() {
    var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    var baseDir = Path.Combine(localAppData, "Konsolidator");
    
    if (!Directory.Exists(baseDir)) {
      Directory.CreateDirectory(baseDir);
    }
    
    return Path.Combine(baseDir, "konsolidator.db");
  }
}
