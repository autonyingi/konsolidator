using Konsolidator.Core.Models;

namespace Konsolidator.Core.Services;

public interface IDataService {
  void InitializeDatabase();
  int CreateJob(string sourceFile);
  void UpdateJobStatus(int jobId, string status, int totalRecords);
  IEnumerable<MigrationJob> GetJobs();
}
