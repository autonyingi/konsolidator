using Konsolidator.Cli.Models;

namespace Konsolidator.Cli.Services;

public interface IDataService {
  void InitializeDatabase();
  int CreateJob(string sourceFile);
  void UpdateJobStatus(int jobId, string status, int totalRecords);
  IEnumerable<MigrationJob> GetJobs();
}
