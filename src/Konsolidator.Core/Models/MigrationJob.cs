namespace Konsolidator.Core.Models;

public class MigrationJob {
  public int Id { get; set; }
  public string SourceFile { get; set; } = string.Empty;
  public string Status { get; set; } = string.Empty;
  public int TotalRecords { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
